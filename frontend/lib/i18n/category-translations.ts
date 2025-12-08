import { QUIZ_CATEGORIES, QuizCategory } from '@/lib/constants/categories'
import { useLanguage } from './language-context'

/**
 * Hook to get translated category name
 * Returns the English category name as the key (for backend) and translated display name
 */
export const useCategoryTranslation = () => {
  const { t } = useLanguage()
  
  const getCategoryDisplayName = (category: string | QuizCategory): string => {
    // Check if the category is in our list of known categories
    const knownCategory = QUIZ_CATEGORIES.find(cat => cat === category) as QuizCategory | undefined
    
    if (knownCategory) {
      return t(`categories.${knownCategory}`)
    }
    
    // If category is not in our list, try to translate it anyway, or return the original
    const translation = t(`categories.${category}`)
    return translation !== `categories.${category}` ? translation : category
  }
  
  const getTranslatedCategories = (): Array<{ value: QuizCategory; label: string }> => {
    return QUIZ_CATEGORIES.map(category => ({
      value: category,
      label: getCategoryDisplayName(category)
    }))
  }
  
  return {
    getCategoryDisplayName,
    getTranslatedCategories
  }
}
