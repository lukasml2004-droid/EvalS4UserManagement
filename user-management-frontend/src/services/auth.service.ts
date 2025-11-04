import httpClient, { authTokenService } from '@/config/http-client'
import type {
LoginRequest,
LoginResponse,
RegisterRequest,
ApiResponse,
UserResponseDto,
} from '@/types'
/**
* ? Service d'authentification
* Gère toutes les opérations liées à la connexion/inscription
*/
class AuthService {
    private readonly BASE_PATH = '/auth'
/**
* ? Connexion utilisateur
*/
    async login(credentials: LoginRequest): Promise<LoginResponse> {
        try {
        // Envoyer les identifiants au backend
        const response = await httpClient.post<ApiResponse<LoginResponse>>(
            `${this.BASE_PATH}/login`,
            credentials
        )
    const loginData = response.data.data!

    // Sauvegarder les tokens
    authTokenService.setTokens(loginData.accessToken, loginData.refreshToken)

    // Sauvegarder les infos utilisateur
    localStorage.setItem('user', JSON.stringify({
        userId: loginData.userId,
        username: loginData.username,
        email: loginData.email,
        firstName: loginData.firstName,
        lastName: loginData.lastName,
        roleName: loginData.roleName,
    }))
    console.log('✅ Connexion réussie !', loginData.username)
    return loginData
    } catch (error: any) {
        console.error('❌ Erreur de connexion:', error)
        const errorMessage = error.response?.data?.message || 'Échec de la connexion'
        throw new Error(errorMessage)
    }
}

async register(userData: RegisterRequest): Promise<UserResponseDto> {
    try {
        const response = await httpClient.post<ApiResponse<UserResponseDto>>(
            `${this.BASE_PATH}/register`,
            userData
        )
        
        console.log(' Inscription réussie !')
        return response.data.data!
    } catch (error: any) {
        console.error(' Erreur d\'inscription:', error)
        const errorMessage = error.response?.data?.message || 'Échec de l\'inscription'
        throw new Error(errorMessage)
    }
}
/**
* ? Déconnexion
*/
async logout(): Promise<void> {
    try {
        await httpClient.post(`${this.BASE_PATH}/logout`)
        console.log(' Déconnexion réussie')
    } catch (error) {
        console.error(' Erreur de déconnexion:', error)
    } finally {
    // Toujours nettoyer les tokens localement
    authTokenService.clearTokens()
    }
}
/**
* ? Récupérer l'utilisateur actuel
*/
getCurrentUser(): LoginResponse | null {
    const userStr = localStorage.getItem('user')
    return userStr ? JSON.parse(userStr) : null
}
/**
* ? Vérifier si connecté
*/
isAuthenticated(): boolean {
    return authTokenService.isAuthenticated()
}
}
// Créer une instance unique (Singleton)
export const authService = new AuthService()