import { Page } from '@playwright/test'

export function navCourses(page: Page) { return page.getByTestId('nav-courses') }
export function navAdmin(page: Page) { return page.getByTestId('nav-admin') }
export function navAdminUsers(page: Page) { return page.getByTestId('nav-admin-users') }
export function navAdminCourses(page: Page) { return page.getByTestId('nav-admin-courses') }

export function courseView(page: Page) { return page.getByTestId('course-view').first() }
export function assignmentsLink(page: Page) { return page.getByTestId('assignments-link') }
export function quizLink(page: Page) { return page.getByTestId('quiz-link') }
export function enrollBtn(page: Page) { return page.getByTestId('enroll-btn') }
export function unenrollBtn(page: Page) { return page.getByTestId('unenroll-btn') }
export function assignmentItem(page: Page) { return page.getByTestId('assignment-item') }
export function assignmentView(page: Page) { return page.getByTestId('assignment-view') }
export function instructorSubmissionsLink(page: Page) { return page.getByTestId('instructor-submissions-link') }
export function adminUsersTable(page: Page) { return page.getByTestId('admin-users-table') }
export function adminCoursesTable(page: Page) { return page.getByTestId('admin-courses-table') }
export function publishToggle(page: Page) { return page.getByTestId('publish-toggle').first() }


export const sel = {
  navCourses: '[data-testid="nav-courses"]',
  navAdmin: '[data-testid="nav-admin"]',
  adminUsersTable: '[data-testid="admin-users-table"]',
  adminCoursesTable: '[data-testid="admin-courses-table"]',
  courseCard: '[data-testid="course-card"]',
  courseViewBtn: '[data-testid="course-view"]',
  enrollBtn: '[data-testid="enroll-btn"]',
  unenrollBtn: '[data-testid="unenroll-btn"]',
  assignmentsLink: '[data-testid="assignments-link"]',
  assignmentView: '[data-testid="assignment-view"]',
  instructorSubmissionsLink: '[data-testid="instructor-submissions-link"]',
  quizLink: '[data-testid="quiz-link"]',
}

