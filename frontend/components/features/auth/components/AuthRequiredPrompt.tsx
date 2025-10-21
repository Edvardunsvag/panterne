'use client'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"
import SignInButton from "@/components/features/auth/components/SignInButton"
import { Lock, ArrowLeft } from "lucide-react"
import { Button } from "@/components/ui/button"
import Link from "next/link"

interface AuthRequiredPromptProps {
  title?: string
  description?: string
  showBackButton?: boolean
}

export function AuthRequiredPrompt({ 
  title = "Sign In Required", 
  description = "Please sign in with GitHub to access this feature.",
  showBackButton = true 
}: AuthRequiredPromptProps) {
  return (
    <div className="flex items-center justify-center min-h-[400px] p-4">
      <Card className="w-full max-w-md text-center">
        <CardHeader>
          <div className="mx-auto flex items-center justify-center h-12 w-12 rounded-full bg-blue-100 mb-4">
            <Lock className="h-6 w-6 text-blue-600" />
          </div>
          <CardTitle>{title}</CardTitle>
          <CardDescription>
            {description}
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <SignInButton />
          {showBackButton && (
            <Button variant="ghost" asChild className="w-full">
              <Link href="/" className="flex items-center gap-2">
                <ArrowLeft className="w-4 h-4" />
                Back to Home
              </Link>
            </Button>
          )}
        </CardContent>
      </Card>
    </div>
  )
}
