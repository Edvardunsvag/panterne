'use client'
import { useAuth } from "@/lib/auth-context"
import { AuthRequiredPrompt } from "@/components/features/auth/components/AuthRequiredPrompt"
import { ReactNode } from "react"

interface ProtectedRouteProps {
  children: ReactNode
  fallback?: ReactNode
  redirectTo?: string
}

export function ProtectedRoute({ 
  children, 
  fallback,
  redirectTo 
}: ProtectedRouteProps) {
  const { user, loading } = useAuth()

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <div className="animate-pulse">
          <div className="h-8 bg-gray-200 rounded w-64 mb-4"></div>
          <div className="h-32 bg-gray-200 rounded"></div>
        </div>
      </div>
    )
  }

  if (!user) {
    return fallback || (
      <AuthRequiredPrompt 
        title="Authentication Required"
        description="You need to sign in to access this page."
        showBackButton={true}
      />
    )
  }

  return <>{children}</>
}
