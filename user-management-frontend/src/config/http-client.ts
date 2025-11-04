import axios, { AxiosInstance, AxiosError, InternalAxiosRequestConfig } from 'axios'

const httpClient: AxiosInstance = axios.create({ 
    baseURL: import.meta.env.VITE_API_BASE_URL, // Ex: http://localhost:5000/api 
    timeout: 30000, // 30 secondes max par requête 
    headers: { 
        'Content-Type': 'application/json', 
    }, 
})

httpClient.interceptors.request.use( 
    (config: InternalAxiosRequestConfig) => { 
    // Récupérer le token du localStorage 
    const token = localStorage.getItem('accessToken')
    // Si un token existe, l'ajouter aux headers 
    if (token && config.headers) { 
        config.headers.Authorization = `Bearer ${token}` 
    } 
    // POURQUOI "Bearer" ? 
    // C'est le format standard pour les tokens JWT : 
    // Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9... 
    return config }, (error) => { 
    // Si erreur avant même d'envoyer la requête 
    return Promise.reject(error) 
    } 
)

// Variable pour éviter les boucles infinies lors du refresh 
let isRefreshing = false 
let failedQueue: any[] = [] 
// Fonction pour traiter la file d'attente 
const processQueue = (error: any, token: string | null = null) => {
    failedQueue.forEach((prom) => { 
        if (error) { 
            prom.reject(error) 
        } else { 
            prom.resolve(token) 
        } 
    }) 
    failedQueue = [] 
}

httpClient.interceptors.response.use( 
    // Si la réponse est OK (status 200-299) 
    (response) => { 
        return response 
    }, 
    // Si erreur 
    async (error: AxiosError) => { 
        const originalRequest = error.config as any 
        // GESTION DU TOKEN EXPIRÉ (401) 
        if (error.response?.status === 401 && !originalRequest._retry) { 
        // Si on est déjà en train de rafraîchir, mettre en file d'attente 
            if (isRefreshing) { 
                return new Promise((resolve, reject) => { 
                    failedQueue.push({ resolve, reject }) 
              }) 
                .then((token) => { 
                    originalRequest.headers['Authorization'] = 'Bearer ' + token 
                    return httpClient(originalRequest) 
                }) 
                .catch((err) => { 
                    return Promise.reject(err) 
            }) 
        } 
        originalRequest._retry = true 
        isRefreshing = true 
        
        const refreshToken = localStorage.getItem('refreshToken') 
        // Si pas de refresh token, déconnecter 
        if (!refreshToken) { 
            isRefreshing = false 
            localStorage.clear() 
            window.location.href = '/login'
            return Promise.reject(error) 
        } 
        try { 
            // Appeler l'endpoint refresh 
            const response = await axios.post(
                 `${import.meta.env.VITE_API_BASE_URL}/auth/refresh`, 
                 { refreshToken } 
                ) 
                
                const { accessToken, refreshToken: newRefreshToken } = response.data.data 
                // Sauvegarder les nouveaux tokens 
                localStorage.setItem('accessToken', accessToken) 
                localStorage.setItem('refreshToken', newRefreshToken) 
                
                // Mettre à jour le header 
                httpClient.defaults.headers.common['Authorization'] = 'Bearer ' + accessToken 
                
                // Traiter la file d'attente 
                processQueue(null, accessToken) 
                
                // Réessayer la requête originale 
                originalRequest.headers['Authorization'] = 'Bearer ' + accessToken 
                return httpClient(originalRequest) 
            } catch (refreshError) { 
                processQueue(refreshError, null) 
                localStorage.clear()
                 window.location.href = '/login' 
                 return Promise.reject(refreshError) 
                } finally { 
                    isRefreshing = false 
                } 
            } 
            // AUTRES ERREURS 
            // Gestion centralisée des erreurs 
            handleApiError(error) 
            
            return Promise.reject(error) 
        } 
    )

    const handleApiError = (error: AxiosError) => { 
        if (error.response) { 
            // Le serveur a répondu avec une erreur (400, 404, 500, etc.) 
            const status = error.response.status 
            const data = error.response.data as any 
            
            switch (status) { 
                case 400:
                    console.error(' Requête invalide:', data.message) 
                    break 
                case 401:
                    console.error(' Non autorisé - Token invalide ou expiré') 
                    break 
                case 403: 
                    console.error(' Accès refusé - Permissions insuffisantes') 
                    break 
                case 404: 
                    console.error(' Ressource non trouvée') 
                    break 
                case 500: 
                    console.error(' Erreur serveur') 
                    break 
                default: 
                    console.error(` Erreur ${status}:`, data.message) 
                } 
            } else if (error.request) { 
                // La requête a été envoyée mais pas de réponse 
                console.error('📡 Pas de réponse du serveur - Vérifiez votre connexion') 
            } else { 
                // Erreur lors de la configuration de la requête 
                console.error('⚙️ Erreur de configuration:', error.message) 
            } 
        }

        export const authTokenService = { 
            // Sauvegarder les tokens après login 
            setTokens: (accessToken: string, refreshToken: string) => {
                localStorage.setItem('accessToken', accessToken) 
                localStorage.setItem('refreshToken', refreshToken) 
            }, 
            // Récupérer le token d'accès 
            getAccessToken: (): string | null => { 
                return localStorage.getItem('accessToken') 
            }, 
            // Récupérer le refresh token 
            getRefreshToken: (): string | null => { 
                return localStorage.getItem('refreshToken') 
            }, 
            // Supprimer tous les tokens (logout) 
            clearTokens: () => { 
                localStorage.removeItem('accessToken') 
                localStorage.removeItem('refreshToken') 
                localStorage.removeItem('user') 
            }, 
            // Vérifier si l'utilisateur est connecté 
            isAuthenticated: (): boolean => { 
                return !!localStorage.getItem('accessToken') 
            }, 
        }

        export default httpClient