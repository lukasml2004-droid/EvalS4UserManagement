import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react'
import { authService } from '@/services'
import type { LoginRequest, LoginResponse, RegisterRequest } from '@/types'
/**
* ? État d'authentification
*/
interface AuthState {
    user: LoginResponse | null
    isLoading: boolean
    isAuthenticated: boolean
}
/**
* ? Actions disponibles dans le context
*/
interface AuthContextType extends AuthState {
    login: (credentials: LoginRequest) => Promise<void>
    register: (userData: RegisterRequest) => Promise<void>
    logout: () => Promise<void>
}

// Créer le Context
const AuthContext = createContext<AuthContextType | undefined>(undefined)
/**
* ? Provider : Fournit le context à toute l'application
*/
export const AuthProvider: React.FC<{ children: ReactNode }> = ({ children }) =>
{
    const [state, setState] = useState<AuthState>({
        user: null,
        isLoading: true,
        isAuthenticated: false,
    })
// Au chargement, vérifier si déjà connecté
    useEffect(() => {
        const initAuth = () => {
            try {
                const isAuth = authService.isAuthenticated()
                if (isAuth) {
                    const user = authService.getCurrentUser()
                    if (user) {
                        setState({
                            user,
                            isLoading: false,
                            isAuthenticated: true,
                        })

                        console.log('✅ Utilisateur déjà connecté:', user.username)
                        } else {
                            setState({
                                user: null,
                                isLoading: false,
                                isAuthenticated: false,
                            })
                        } 
                    } else {
                        setState({
                            user: null,
                            isLoading: false,
                            isAuthenticated: false,
                        })
                    }
                } catch (error) {
                    console.error('Erreur init auth:', error)
                    setState({
                        user: null,
                        isLoading: false,
                        isAuthenticated: false,
                        })
                    }
                }
            initAuth()
        }, 
        [])

        const login = async (credentials: LoginRequest): Promise<void> => {
            try {
                setState(prev => ({ ...prev, isLoading: true }))
                const user = await authService.login(credentials)
                setState({
                    user,
                    isLoading: false,
                    isAuthenticated: true,
                })
                
                console.log('✅ Connecté avec succès !')
                } catch (error) {
                    setState(prev => ({ ...prev, isLoading: false }))
                    throw error
                }
            }
/**
* ? Fonction d'inscription
*/
const register = async (userData: RegisterRequest): Promise<void> => {
    try {
        setState(prev => ({ ...prev, isLoading: true }))
        await authService.register(userData)
        setState(prev => ({ ...prev, isLoading: false }))

        console.log('✅ Inscription réussie !')

    } catch (error) {
        setState(prev => ({ ...prev, isLoading: false }))
    throw error
    }
}
/**
* ? Fonction de déconnexion
*/
const logout = async (): Promise<void> => {
    try {
        await authService.logout()
        setState({
            user: null,
            isLoading: false,
            isAuthenticated: false,
        })

        console.log('✅ Déconnecté avec succès')
        } catch (error) {
        console.error('Erreur déconnexion:', error)
    }
}

const value: AuthContextType = {
    ...state,
    login,
    register,
    logout,
}
return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export const useAuth = (): AuthContextType => {
    const context = useContext(AuthContext)
    if (context === undefined) {
    throw new Error('useAuth doit être utilisé dans AuthProvider')
}
return context
}