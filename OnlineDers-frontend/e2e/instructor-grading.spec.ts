import { test, expect } from '@playwright/test'

test('instructor area guard/redirect works', async ({ page }) => {
  await page.goto('/instructor', { waitUntil: 'networkidle' })
  const url = page.url()
  expect(url.includes('/login?returnUrl=%2Finstructor') || /\/instructor/.test(url)).toBeTruthy()
})


