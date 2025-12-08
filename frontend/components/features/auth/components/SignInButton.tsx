'use client'
import { useAuth } from "@/lib/auth-context"
import { useLanguage } from "@/lib/i18n/language-context"
import { Button } from "@/components/ui/button"
import { Github } from "lucide-react"

const SignInButton = () => {
  const { signInWithGitHub } = useAuth()
  const { t } = useLanguage()
  
  return (
    <Button 
      variant="outline" 
      className="flex items-center justify-center gap-2 h-11 hover:bg-accent"
      onClick={signInWithGitHub}
      aria-label={t('auth.signInWithGitHub')}
    >
      <Github className="w-5 h-5" />
      {t('auth.signInWithGitHub')}
    </Button>
  )
}

export default SignInButton