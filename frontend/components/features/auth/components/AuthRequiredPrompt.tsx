'use client'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"
import SignInButton from "@/components/features/auth/components/SignInButton"
import { useLanguage } from "@/lib/i18n/language-context"
import { Lock, ArrowLeft } from "lucide-react"
import { Button } from "@/components/ui/button"
import Link from "next/link"

interface AuthRequiredPromptProps {
  title?: string
  description?: string
  showBackButton?: boolean
}

export function AuthRequiredPrompt({ 
  title, 
  description,
  showBackButton = true 
}: AuthRequiredPromptProps) {
  const { t } = useLanguage()
  const finalTitle = title || t('auth.signInRequired')
  const finalDescription = description || t('auth.signInDescription')
  return (
    <div className="flex items-center justify-center min-h-[400px] p-4">
      <Card className="w-full max-w-md text-center">
        <CardHeader>
          <div className="mx-auto flex items-center justify-center h-12 w-12 rounded-full bg-blue-100 mb-4">
            <Lock className="h-6 w-6 text-blue-600" />
          </div>
          <CardTitle>{finalTitle}</CardTitle>
          <CardDescription>
            {finalDescription}
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <SignInButton />
          {showBackButton && (
            <Button variant="ghost" asChild className="w-full">
              <Link href="/" className="flex items-center gap-2">
                <ArrowLeft className="w-4 h-4" />
                {t('auth.backToHome')}
              </Link>
            </Button>
          )}
        </CardContent>
      </Card>
    </div>
  )
}
