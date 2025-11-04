import React, { useState } from 'react'
import { useAuth } from '@/contexts/AuthContext'
import type { LoginRequest } from '@/types'

const LoginPage: React.FC = () => {
    const { login, isLoading } = useAuth()

    const [formData, setFormData] = useState<LoginRequest>({

        username: '',
        password: '',
        rememberMe: false,
    })

    const [error, setError] = useState<string>('')
    const [success, setSuccess] = useState<boolean>(false)
    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const { name, value, type, checked } = e.target
        setFormData(prev => ({
            ...prev,
            [name]: type === 'checkbox' ? checked : value,
        }))
    }

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault()
        setError('')
        setSuccess(false)

        // Validation simple
        if (!formData.username || !formData.password) {
            setError('Veuillez remplir tous les champs')
            return
        }  
        try {
            console.log('? Tentative de connexion...', formData.username)
            await login(formData)
            setSuccess(true)
            console.log('✅ Connexion réussie !')

            // Redirection après 1 seconde
            setTimeout(() => {
                window.location.href = '/dashboard'
            }, 1000)
        } catch (err: any) {
            console.error('❌ Erreur:', err)
            setError(err.message || 'Erreur de connexion')
        }
    }
    return (
    <div style={styles.container}>
    <div style={styles.card}>
    <h1 style={styles.title}>? Connexion</h1>
    <p style={styles.subtitle}>Connectez-vous à votre compte</p>
    {
        error && (
        <div style={styles.errorBox}>
            ❌ {error}
        </div>
    )}
    {success && (
        <div style={styles.successBox}>
        ✅ Connexion réussie ! Redirection...
        </div>
    )}
    <form onSubmit={handleSubmit} style={styles.form}>
    <div style={styles.inputGroup}>
    <label style={styles.label}>Nom d'utilisateur ou Email</label>
    <input
        type="text"
        name="username"
        value={formData.username}
        onChange={handleChange}
        placeholder="admin"
        style={styles.input}
        disabled={isLoading}
    />
    </div>
        <div style={styles.inputGroup}>
        <label style={styles.label}>Mot de passe</label>
        <input
            type="password"
            name="password"
            value={formData.password}
            onChange={handleChange}
            placeholder="••••••••"
            style={styles.input}
            disabled={isLoading}
        />
    </div>
    <div style={styles.checkboxGroup}>
    <input
        type="checkbox"
        name="rememberMe"
        checked={formData.rememberMe}
        onChange={handleChange}
        disabled={isLoading}
    />
    <label style={styles.checkboxLabel}>Se souvenir de moi</label>
    </div>
    <button
        type="submit"
        style={isLoading ? styles.buttonDisabled : styles.button}
        disabled={isLoading}
        >
    {isLoading ? '⏳ Connexion...' : '? Se connecter'}
    </button>
    </form>
    <div style={styles.footer}>
        <p style={styles.footerText}>
            Utilisateur de test : <strong>admin</strong> / Mot de passe : (voir backend)
        </p>
        </div>
    </div>
</div>
)
}
// Styles simples
const styles: Record<string, React.CSSProperties> = {
    container: {
        minHeight: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
        padding: '20px',
    },
    card: {
        background: 'white',
        borderRadius: '10px',
        padding: '40px',
        boxShadow: '0 10px 40px rgba(0,0,0,0.2)',
        maxWidth: '400px',
        width: '100%',
    },
    title: {
        fontSize: '32px',
        fontWeight: 'bold',
        textAlign: 'center',
        marginBottom: '10px',
        color: '#333',
    },
    subtitle: {
        textAlign: 'center',
        color: '#666',
        marginBottom: '30px',
    },
    errorBox: {
        background: '#fee',
        color: '#c33',
        padding: '12px',
        borderRadius: '5px',
        marginBottom: '20px',
        border: '1px solid #fcc',
    },
    successBox: {
        background: '#efe',
        color: '#3c3',
        padding: '12px',
        borderRadius: '5px',
        marginBottom: '20px',
        border: '1px solid #cfc',
    },
    form: {
        display: 'flex',
        flexDirection: 'column',
        gap: '15px',
    },
    inputGroup: {
        display: 'flex',
        flexDirection: 'column',
    },
    label: {
        fontSize: '14px',
        fontWeight: '500',
        marginBottom: '5px',
        color: '#333',
    },  
    input: {
        padding: '12px',
        border: '2px solid #ddd',
        borderRadius: '5px',
        fontSize: '16px',
        transition: 'border 0.3s',
    },
    checkboxGroup: {
        display: 'flex',
        alignItems: 'center',
        gap: '8px',
    },
    checkboxLabel: {
        fontSize: '14px',
        color: '#666',
    },
    button: {
        padding: '14px',
        background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
        color: 'white',
        border: 'none',
        borderRadius: '5px',
        fontSize: '16px',
        fontWeight: 'bold',
        cursor: 'pointer',
        marginTop: '10px',
    },
    buttonDisabled: {
        padding: '14px',
        background: '#ccc',
        color: '#666',
        border: 'none',
        borderRadius: '5px',
        fontSize: '16px',
        fontWeight: 'bold',
        cursor: 'not-allowed',
        marginTop: '10px',
    },
    footer: {
        marginTop: '20px',
        paddingTop: '20px',
        borderTop: '1px solid #eee',
    },
    footerText: {
        fontSize: '12px',
        textAlign: 'center',
        color: '#666',
    },
}
export default LoginPage