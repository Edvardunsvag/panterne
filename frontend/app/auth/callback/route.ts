import { NextRequest, NextResponse } from 'next/server'

export async function GET(request: NextRequest) {
  try {
    console.log('=== AUTH CALLBACK START ===')
    
    const { searchParams, origin } = new URL(request.url)
    const code = searchParams.get('code')
    const error = searchParams.get('error')
    const errorDescription = searchParams.get('error_description')
    const next = searchParams.get('next') ?? '/'

    console.log('Auth callback - Code:', code ? 'present' : 'missing')
    console.log('Auth callback - Error:', error)
    console.log('Auth callback - Origin:', origin)
    console.log('Auth callback - Next:', next)

    // Check for OAuth errors
    if (error) {
      console.log('Auth callback - OAuth error:', error, errorDescription)
      return NextResponse.redirect(`${origin}/auth/auth-code-error`)
    }

    // If there's a code, try to exchange it
    if (code) {
      console.log('Auth callback - Attempting code exchange...')
      
      // Dynamic import to avoid build-time execution
      const { supabase } = await import('@/lib/supabase')
      
      const { data, error: exchangeError } = await supabase.auth.exchangeCodeForSession(code)
      
      console.log('Auth callback - Exchange result:', exchangeError ? `Error: ${exchangeError.message}` : 'Success')
      
      if (exchangeError) {
        console.log('Auth callback - Exchange failed, redirecting to error page')
        return NextResponse.redirect(`${origin}/auth/auth-code-error`)
      }
    }

    // Always redirect to home - the client-side auth context will handle the session
    console.log('Auth callback - Redirecting to home, client will handle session')
    return NextResponse.redirect(`${origin}${next}`)

  } catch (error) {
    console.error('Auth callback - Unexpected error:', error)
    return NextResponse.redirect(`${request.url.split('/auth/callback')[0]}/auth/auth-code-error`)
  }
} 