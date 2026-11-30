import { useState, useEffect } from 'react'

import authService from '../services/authService'
import { AuthContext } from './authContextBase.js'

const TOKEN_KEY = 'eventhub_token'

export function AuthProvider({ children }) {
  const [token, setToken] = useState(
    () => sessionStorage.getItem(TOKEN_KEY)
  )

  const [user, setUser] = useState(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    let active = true

    async function restoreSession() {
      if (!token) {
        setUser(null)
        setLoading(false)
        return
      }

      try {
        const profile = await authService.getProfile(token)

        if (active) {
          setUser(profile)
        }
      } catch {
        if (active) {
          sessionStorage.removeItem(TOKEN_KEY)
          setToken(null)
          setUser(null)
        }
      } finally {
        if (active) {
          setLoading(false)
        }
      }
    }

    restoreSession()

    return () => {
      active = false
    }
  }, [token])

  async function login(credentials) {
    const response = await authService.login(credentials)

    const profile = await authService.getProfile(
      response.token
    )

    sessionStorage.setItem(TOKEN_KEY, response.token)

    setToken(response.token)
    setUser(profile)

    return profile
  }

  async function register(userData) {
    const response = await authService.register(userData)

    const profile = await authService.getProfile(
      response.token
    )

    sessionStorage.setItem(TOKEN_KEY, response.token)

    setToken(response.token)
    setUser(profile)

    return profile
  }

  async function refreshProfile() {
    if (!token) {
      throw new Error('Please login again.')
    }

    const profile = await authService.getProfile(token)

    setUser(profile)

    return profile
  }

  async function updateProfile(profileData) {
    if (!token) {
      throw new Error('Please login again.')
    }

    await authService.updateProfile(profileData, token)

    return await refreshProfile()
  }

  async function changePassword(passwordData) {
    if (!token) {
      throw new Error('Please login again.')
    }

    await authService.changePassword(passwordData, token)

    logout()
  }

  function logout() {
    sessionStorage.removeItem(TOKEN_KEY)

    setToken(null)
    setUser(null)
  }

  return (
    <AuthContext.Provider
      value={{
        user,
        token,
        loading,
        isAuthenticated: Boolean(token && user),
        login,
        register,
        refreshProfile,
        updateProfile,
        changePassword,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  )
}