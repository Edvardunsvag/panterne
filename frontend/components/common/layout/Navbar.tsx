'use client'
import { useAuth } from "@/lib/auth-context"
import { SignOutButton } from "@/components/features/auth/components/SignOutButton"
import SignInButton from "@/components/features/auth/components/SignInButton"
import { Avatar, AvatarFallback, AvatarImage } from "@/components/ui/avatar"

export function Navbar() {
  const { user, loading } = useAuth()

  return (
    <nav className="w-full h-16 border-b border-border bg-background">
      <div className="max-w-6xl h-full mx-auto px-4 flex items-center justify-between">
        <div className="text-xl font-semibold">
          Panterne Quiz 🐭
        </div>
        
        <div className="flex items-center gap-4">
          {loading ? (
            <div className="flex items-center gap-2">
              <div className="w-8 h-8 rounded-full bg-gray-200 animate-pulse" />
              <div className="w-20 h-4 bg-gray-200 rounded animate-pulse" />
            </div>
          ) : user ? (
            <div className="flex items-center gap-4">
              <SignOutButton />
            </div>
          ) : (
            <SignInButton />
          )}
        </div>
      </div>
    </nav>
  )
} 