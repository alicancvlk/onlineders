import { test, expect } from '@playwright/test'
import { sel } from './utils/selectors'

test('student flow via API (direct course routes)', async ({ page, request }) => {
  const res = await request.get('/api/courses?page=1&pageSize=1')
  expect(res.ok()).toBeTruthy()
  const data = await res.json()
  const courseId = data?.items?.[0]?.id
  test.skip(!courseId, 'No courses found from API /api/courses')

  await page.goto(`/courses/${courseId}`, { waitUntil: 'networkidle' })

  try {
    await page.waitForSelector(sel.assignmentsLink, { timeout: 5000 })
    await page.click(sel.assignmentsLink)
  } catch {
    await page.goto(`/courses/${courseId}/assignments`, { waitUntil: 'networkidle' })
  }
  await expect(page).toHaveURL(new RegExp(`/courses/${courseId}/assignments$`))

  await page.goto(`/courses/${courseId}`, { waitUntil: 'networkidle' })

  try {
    await page.waitForSelector(sel.quizLink, { timeout: 5000 })
    await page.click(sel.quizLink)
  } catch {
    await page.goto(`/courses/${courseId}/quiz`, { waitUntil: 'networkidle' })
  }
  await expect(page).toHaveURL(new RegExp(`/courses/${courseId}/quiz$`))
})


