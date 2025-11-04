export interface User { 
    id: number 
    username: string 
    email: string 
    firstName?: string 
    lastName?: string 
    phoneNumber?: string 
    roleId: number 
    roleName?: string 
    isActive: boolean 
    emailConfirmed: boolean 
    twoFactorEnabled: boolean 
    createdAt: string 
    updatedAt?: string 
    lastLoginAt?: string 
    lastPasswordChangeAt?: string 
}

export interface UserResponseDto { 
    id: number 
    username: string 
    email: string 
    firstName?: string 
    lastName?: string 
    phoneNumber?: string 
    roleName: string 
    isActive: boolean 
    emailConfirmed: boolean 
    createdAt: string 
    lastLoginAt?: string 
}

export interface UserStatsDto { 
    totalLogins: number 
    lastLoginAt?: string 
    accountAge: number 
    failedLoginAttempts: number
}