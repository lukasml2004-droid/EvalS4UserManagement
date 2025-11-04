export interface LoginRequest { 
    username: string // Nom d'utilisateur ou email 
    password: string // Mot de passe 
    rememberMe?: boolean // Rester connecté 
}

export interface LoginResponse { 
    userId: number 
    username: string 
    email: string 
    firstName?: string 
    lastName?: string 
    roleName: string 
    accessToken: string 
    refreshToken: string 
    expiresIn: number // En secondes 
}

export interface RegisterRequest { 
    username: string 
    email: string 
    password: string 
    confirmPassword: string 
    firstName?: string 
    lastName?: string 
    phoneNumber?: string 
    acceptTerms: boolean 
    subscribeToNewsletter?: boolean 
}

export interface ChangePasswordRequest { 
    currentPassword: string 
    newPassword: string 
    confirmNewPassword: string 
}

export interface ResetPasswordRequest { 
    email: string 
}

export interface ConfirmPasswordResetRequest { 
    token: string 
    newPassword: string 
    confirmNewPassword: string 
}

export interface RefreshTokenRequest { 
    refreshToken: string 
}