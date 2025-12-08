'use client'

import { useAuth } from "@/lib/auth-context"
import { useLanguage } from "@/lib/i18n/language-context"
import {
  Sidebar,
  SidebarContent,
  SidebarHeader,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
} from "@/components/ui/sidebar"
import { BookOpen, Trophy, BarChart3 } from "lucide-react"
import { useSearchParams, useRouter } from "next/navigation"
import { cn } from "@/lib/utils"

const navigationItems = [
  {
    titleKey: "nav.quiz",
    icon: BookOpen,
    id: "quiz",
  },
  {
    titleKey: "nav.myScores",
    icon: Trophy,
    id: "scores",
    requiresAuth: true,
  },
  {
    titleKey: "nav.leaderboard",
    icon: BarChart3,
    id: "leaderboard",
  },
]

export function AppSidebar() {
  const { user } = useAuth()
  const { t } = useLanguage()
  const searchParams = useSearchParams()
  const router = useRouter()
  const activeTab = searchParams?.get('tab') || 'quiz'

  const handleNavigation = (tabId: string) => {
    if (tabId === 'quiz') {
      router.push('/')
    } else {
      router.push(`/?tab=${tabId}`)
    }
  }

  return (
    <Sidebar collapsible="icon" className="border-r bg-[#FCF9F1]">
      <SidebarHeader className="border-b border-gray-200 pb-4">
        <div className="flex items-center gap-3 px-4 py-4">
          <div className="flex items-center justify-center w-10 h-10 rounded-full bg-gradient-to-br from-yellow-400 to-orange-500 shadow-md">
            <span className="text-xl">🐭</span>
          </div>
          <div className="flex flex-col">
            <span className="text-lg font-semibold text-gray-900">Panterne</span>
            <span className="text-xs text-gray-600">Quiz</span>
          </div>
        </div>
      </SidebarHeader>
      <SidebarContent className="px-3 py-4">
        <SidebarMenu className="space-y-2">
          {navigationItems.map((item) => {
            const isActive = activeTab === item.id
            const isDisabled = item.requiresAuth && !user
            
            return (
              <SidebarMenuItem key={item.id}>
                <SidebarMenuButton
                  isActive={isActive}
                  disabled={isDisabled}
                  onClick={() => !isDisabled && handleNavigation(item.id)}
                  className={cn(
                    "w-full rounded-md transition-all duration-200 mx-0",
                    isActive && "bg-[#B8E6D3] text-gray-900 font-medium shadow-sm",
                    !isActive && !isDisabled && "hover:bg-gray-100/80 text-gray-700",
                    isDisabled && "opacity-50 cursor-not-allowed"
                  )}
                >
                  <div className="flex items-center gap-3 px-3 py-2.5 w-full">
                    <item.icon className={cn(
                      "w-5 h-5 flex-shrink-0",
                      isActive ? "text-gray-900" : "text-gray-600"
                    )} />
                    <span className="text-sm">{t(item.titleKey)}</span>
                  </div>
                </SidebarMenuButton>
              </SidebarMenuItem>
            )
          })}
        </SidebarMenu>
      </SidebarContent>
    </Sidebar>
  )
}
