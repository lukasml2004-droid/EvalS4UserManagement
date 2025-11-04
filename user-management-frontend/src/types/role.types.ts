export interface Role { 
    id: number 
    name: string
    description?: string 
    createdAt: string 
}

export interface RoleResponseDto { 
    id: number 
    name: string 
    description?: string 
}