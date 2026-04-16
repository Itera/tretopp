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
