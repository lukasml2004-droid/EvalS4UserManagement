import httpClient from '@/config/http-client'
import type {
ApiResponse,
UserResponseDto,
PagedResponse,
} from '@/types'
/**
* ? Service de gestion des utilisateurs
*/
class UserService {
    private readonly BASE_PATH = '/users'
/**
* ? Récupérer tous les utilisateurs
*/
    async getAllUsers(): Promise<UserResponseDto[]> {
        try {
            const response = await httpClient.get<ApiResponse<UserResponseDto[]>>(
            this.BASE_PATH
            )
        return response.data.data || []
    } catch (error: any) {
    console.error('❌ Erreur récupération users:', error)
    throw new Error(error.response?.data?.message || 'Échec récupération')
    }
}

async getUsersPaged(
    pageNumber: number = 1,
    pageSize: number = 10,
    searchTerm?: string,
): Promise<PagedResponse<UserResponseDto>> {
    try {
        const params: any = { pageNumber, pageSize }
        if (searchTerm) params.searchTerm = searchTerm
        
        const response = await
    httpClient.get<ApiResponse<PagedResponse<UserResponseDto>>>(
        `${this.BASE_PATH}/paged`,
        { params }
    )
    return response.data.data!
    } catch (error: any) {
        console.error(' Erreur pagination:', error)
        throw new Error(error.response?.data?.message || 'Échec pagination')
    }
}
/**
* ? Récupérer un utilisateur par ID
*/
async getUserById(id: number): Promise<UserResponseDto> {
    try {
        const response = await httpClient.get<ApiResponse<UserResponseDto>>(
        `${this.BASE_PATH}/${id}`
    )
    return response.data.data!
    } catch (error: any) {
        console.error(' Utilisateur non trouvé:', error)
        throw new Error('Utilisateur non trouvé')
    }
}
/**
* ?￯ﾸﾏ Supprimer un utilisateur
*/
async deleteUser(id: number): Promise<void> {
    try {
        await httpClient.delete(`${this.BASE_PATH}/${id}`)
        console.log(' Utilisateur supprimé')
    } catch (error: any) {
        console.error(' Erreur suppression:', error)
        throw new Error(error.response?.data?.message || 'Échec suppression')
        }
    }
}
export const userService = new UserService()