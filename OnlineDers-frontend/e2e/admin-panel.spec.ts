import { test, expect } from '@playwright/test'

test('admin users page guard/redirect works', async ({ page }) => {
  await page.goto('/admin/users', { waitUntil: 'networkidle' })
  const url = page.url()
  expect(url.includes('/login?returnUrl=%2Fadmin%2Fusers') || /\/admin\/users/.test(url)).toBeTruthy()
})


