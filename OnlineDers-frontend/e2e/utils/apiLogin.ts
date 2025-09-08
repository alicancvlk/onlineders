import { request, Page, APIRequestContext, expect } from '@playwright/test'

export async function apiLogin(email: string, password: string, baseURL: string | undefined): Promise<string> {
  const base = baseURL || process.env.E2E_BASE_URL || 'http://localhost:5269'
  const ctx: APIRequestContext = await request.newContext({ baseURL: base })
  const res = await ctx.post('/api/auth/login', {
    data: { email, password },
  })
  expect(res.ok()).toBeTruthy()
  const data = await res.json()
  const token = data.token || data.accessToken || data.jwt
  expect(token).toBeTruthy()
  return token
}

export async function primeAuthStorage(page: Page, token: string) {
  await page.addInitScript((tk) => {
    try { localStorage.setItem('token', tk as string) } catch {}
  }, token)
}


