import { useState, useEffect } from 'react';
import { useAuth } from '@/lib/auth-context';
import { apiClient, UserDto, QuizSessionDto } from '@/lib/api-client';

export const useUser = () => {
  const { user: authUser } = useAuth();
  const [user, setUser] = useState<UserDto | null>(null);
  const [quizSessions, setQuizSessions] = useState<QuizSessionDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const loadUserQuizSessions = async (userId: string, category?: string) => {
    const sessionsResult = await apiClient.getUserQuizSessions(userId, category);
    if (sessionsResult.data) {
      setQuizSessions(sessionsResult.data);
    }
  };

  const refreshUserQuizSessions = async (category?: string) => {
    if (user && user.id) {
      await loadUserQuizSessions(user.id, category);
    }
  };

  useEffect(() => {
    if (authUser) {
      setUser(authUser as UserDto);
      if (authUser.id) {
        loadUserQuizSessions(authUser.id);
      }
    } else {
      setUser(null);
      setQuizSessions([]);
    }
  }, [authUser]);

  return {
    user,
    quizSessions,
    loading,
    error,
    refreshUserQuizSessions
  };
};
