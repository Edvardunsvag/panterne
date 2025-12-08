'use client'
import { AuthRequiredPrompt } from "@/components/features/auth/components/AuthRequiredPrompt"
import { Leaderboard } from "@/components/features/leaderboard/components/Leaderboard"
import QuizGenerator from "@/components/features/quiz/components/QuizGenerator"
import { UserScore } from "@/components/features/user/components/UserScore"
import { useAuth } from "@/lib/auth-context"
import { useLanguage } from "@/lib/i18n/language-context"
import { useSearchParams } from "next/navigation"
import { SidebarTrigger } from "@/components/ui/sidebar"
import SignInButton from "@/components/features/auth/components/SignInButton"
import { SignOutButton } from "@/components/features/auth/components/SignOutButton"
import { LanguageToggle } from "@/components/common/language/LanguageToggle"
import { Suspense } from "react"

function HomeContent() {
  const { user, loading } = useAuth()
  const { t } = useLanguage()
  const searchParams = useSearchParams()
  const activeTab = searchParams?.get('tab') || 'quiz'

  if (loading) {
    return (
      <div className="flex flex-col min-h-screen">
        <header className="flex h-16 shrink-0 items-center gap-2 border-b px-4">
          <SidebarTrigger />
        </header>
        <div className="flex-1 p-8">
          <div className="max-w-6xl mx-auto">
            <div className="animate-pulse">
              <div className="h-8 bg-gray-200 rounded w-64 mb-8"></div>
              <div className="h-12 bg-gray-200 rounded mb-6"></div>
              <div className="h-96 bg-gray-200 rounded"></div>
            </div>
          </div>
        </div>
      </div>
    )
  }

  return (
    <div className="flex flex-col min-h-screen">
      <header className="flex h-16 shrink-0 items-center justify-between gap-2 border-b border-gray-200 bg-white px-4">
        <SidebarTrigger />
        <div className="flex items-center gap-4">
          <LanguageToggle />
          {user ? (
            <SignOutButton />
          ) : (
            <SignInButton />
          )}
        </div>
      </header>
      <main className="flex-1 p-8">
        <div className="max-w-6xl mx-auto">
          {activeTab === 'quiz' && (
            <div className="max-w-3xl mx-auto">
              <QuizGenerator />
            </div>
          )}
          
          {activeTab === 'scores' && (
            <div className="max-w-4xl mx-auto">
              {user ? (
                <UserScore />
              ) : (
                <AuthRequiredPrompt 
                  title={t('page.signInRequired')}
                  description={t('page.signInToViewScores')}
                  showBackButton={false}
                />
              )}
            </div>
          )}
          
          {activeTab === 'leaderboard' && (
            <div className="max-w-4xl mx-auto">
              <Leaderboard />
            </div>
          )}
        </div>
      </main>
    </div>
  )
}

export default function Home() {
  return (
    <Suspense fallback={
      <div className="flex flex-col min-h-screen">
        <header className="flex h-16 shrink-0 items-center gap-2 border-b px-4">
          <SidebarTrigger />
        </header>
        <div className="flex-1 p-8">
          <div className="max-w-6xl mx-auto">
            <div className="animate-pulse">
              <div className="h-8 bg-gray-200 rounded w-64 mb-8"></div>
              <div className="h-12 bg-gray-200 rounded mb-6"></div>
              <div className="h-96 bg-gray-200 rounded"></div>
            </div>
          </div>
        </div>
      </div>
    }>
      <HomeContent />
    </Suspense>
  )
}