'use client'
import { AuthRequiredPrompt } from "@/components/features/auth/components/AuthRequiredPrompt"
import { Leaderboard } from "@/components/features/leaderboard/components/Leaderboard"
import QuizGenerator from "@/components/features/quiz/components/QuizGenerator"
import { UserScore } from "@/components/features/user/components/UserScore"
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs"
import { useAuth } from "@/lib/auth-context"
import { BarChart3, Trophy } from "lucide-react"

export default function Home() {
  const { user, loading } = useAuth()

  if (loading) {
    return (
      <div className="min-h-screen bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
        <div className="max-w-6xl mx-auto">
          <div className="animate-pulse">
            <div className="h-8 bg-gray-200 rounded w-64 mx-auto mb-8"></div>
            <div className="h-12 bg-gray-200 rounded mb-6"></div>
            <div className="h-96 bg-gray-200 rounded"></div>
          </div>
        </div>
      </div>
    )
  }

  return (
    <main className="min-h-screen bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-6xl mx-auto">
        <h1 className="text-3xl font-bold text-center text-gray-900 mb-8">Panter Quiz 🐭</h1>
        
        
        <Tabs defaultValue="quiz" className="w-full">
          <TabsList className="grid w-full grid-cols-3">
            <TabsTrigger value="quiz" className="flex items-center gap-2">
              <BarChart3 className="w-4 h-4" />
              Quiz
            </TabsTrigger>
            <TabsTrigger value="scores" disabled={!user} className="flex items-center gap-2">
              <Trophy className="w-4 h-4" />
              My Scores {!user && "(Login Required)"}
            </TabsTrigger>
            <TabsTrigger value="leaderboard" className="flex items-center gap-2">
              <BarChart3 className="w-4 h-4" />
              Leaderboard
            </TabsTrigger>
          </TabsList>
          
          <TabsContent value="quiz" className="mt-6">
            <div className="max-w-3xl mx-auto">
              <QuizGenerator />
            </div>
          </TabsContent>
          
          <TabsContent value="scores" className="mt-6">
            <div className="max-w-4xl mx-auto">
              {user ? (
                <UserScore />
              ) : (
                <AuthRequiredPrompt 
                  title="Sign In Required"
                  description="Please sign in with GitHub to view your quiz scores and track your progress."
                  showBackButton={false}
                />
              )}
            </div>
          </TabsContent>
          
          <TabsContent value="leaderboard" className="mt-6">
            <div className="max-w-4xl mx-auto">
              <Leaderboard />
            </div>
          </TabsContent>
        </Tabs>
      </div>
    </main>
  )
}