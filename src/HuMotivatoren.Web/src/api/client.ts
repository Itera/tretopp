export interface MotivationRequest {
  task: string
  persona?: string
}

export interface MotivationResponse {
  headline: string
  pep: string
  facts: string[]
  suggestions: string[]
}

export async function motivate(req: MotivationRequest): Promise<MotivationResponse> {
  const res = await fetch('/api/motivate', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(req),
  })
  if (!res.ok) {
    throw new Error(`Motivate request failed: ${res.status}`)
  }
  return (await res.json()) as MotivationResponse
}

export type StatusLevel = 'ok' | 'degraded' | 'down' | 'not_configured'

export interface StatusCheck {
  name: string
  status: StatusLevel
  detail: string
}

export interface AppStatus {
  overall: Exclude<StatusLevel, 'not_configured'>
  version: string
  environment: string
  startedAt: string
  uptimeSeconds: number
  checks: StatusCheck[]
}

export async function getStatus(): Promise<AppStatus> {
  const res = await fetch('/api/status')
  if (!res.ok) {
    throw new Error(`Status request failed: ${res.status}`)
  }
  return (await res.json()) as AppStatus
}
