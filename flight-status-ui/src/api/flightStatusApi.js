const DEFAULT_BASE_URL = ''

function getApiBaseUrl() {
  const rawBaseUrl =
    import.meta.env.VITE_API_BASE_URL ??
    import.meta.env.VITE_FLIGHT_STATUS_API_BASE_URL ??
    DEFAULT_BASE_URL

  if (!rawBaseUrl) {
    return ''
  }

  return /^https?:\/\//i.test(rawBaseUrl) ? rawBaseUrl : `https://${rawBaseUrl}`
}

function pickField(source, camelKey, pascalKey) {
  return source?.[camelKey] ?? source?.[pascalKey] ?? null
}

function normalizeFlightStatusPayload(payload) {
  if (!payload || typeof payload !== 'object') {
    return payload
  }

  return {
    flightNumber: pickField(payload, 'flightNumber', 'FlightNumber'),
    date: pickField(payload, 'date', 'Date'),
    status: pickField(payload, 'status', 'Status'),
    scheduledDeparture: pickField(payload, 'scheduledDeparture', 'ScheduledDeparture'),
    scheduledArrival: pickField(payload, 'scheduledArrival', 'ScheduledArrival'),
    actualDeparture: pickField(payload, 'actualDeparture', 'ActualDeparture'),
    actualArrival: pickField(payload, 'actualArrival', 'ActualArrival'),
    terminal: pickField(payload, 'terminal', 'Terminal'),
    gate: pickField(payload, 'gate', 'Gate'),
    delayReason: pickField(payload, 'delayReason', 'DelayReason'),
    lastUpdatedUtc: pickField(payload, 'lastUpdatedUtc', 'LastUpdatedUtc'),
    message: pickField(payload, 'message', 'Message'),
  }
}

function normalizeApiError(error, fallbackMessage) {
  if (error && error.name === 'AbortError') {
    const normalizedError = new Error('The request was canceled.')
    normalizedError.name = 'AbortError'
    return normalizedError
  }

  if (error && error.name === 'TypeError') {
    const normalizedError = new Error('We could not reach the flight status service. Check your connection and try again.')
    normalizedError.name = 'NetworkError'
    return normalizedError
  }

  if (error instanceof Error) {
    const normalizedError = new Error(error.message || fallbackMessage)
    normalizedError.name = error.name || 'FlightStatusApiError'
    return normalizedError
  }

  const normalizedError = new Error(fallbackMessage)
  normalizedError.name = 'FlightStatusApiError'
  return normalizedError
}

async function readJsonResponse(response) {
  try {
    return await response.json()
  } catch {
    throw normalizeApiError(null, 'The server returned an invalid response.')
  }
}

async function readErrorMessage(response) {
  const body = await response.text()
  const trimmedBody = body.trim()

  if (trimmedBody) {
    return trimmedBody
  }

  if (response.status === 404) {
    return 'No flight status was found for that flight and date.'
  }

  if (response.status >= 500) {
    return 'The flight status service ran into a problem. Please try again.'
  }

  return 'Unable to load flight status.'
}

export async function fetchFlightStatus(flightNumber, date) {
  try {
    const query = new URLSearchParams({
      flightNumber,
      date,
    })

    const response = await fetch(`${getApiBaseUrl()}/flights/status?${query.toString()}`)

    if (!response.ok) {
      throw normalizeApiError(new Error(await readErrorMessage(response)), 'Unable to load flight status.')
    }

    return normalizeFlightStatusPayload(await readJsonResponse(response))
  } catch (error) {
    throw normalizeApiError(error, 'Unable to load flight status.')
  }
}
