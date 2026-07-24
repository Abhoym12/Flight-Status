const dateFormatter = new Intl.DateTimeFormat('en-US', {
  month: 'short',
  day: 'numeric',
  year: 'numeric',
})

const timeFormatter = new Intl.DateTimeFormat('en-US', {
  hour: 'numeric',
  minute: '2-digit',
})

function toDate(value) {
  if (!value) {
    return null
  }

  const date = value instanceof Date ? value : new Date(value)

  if (Number.isNaN(date.getTime())) {
    return null
  }

  if (date.getUTCFullYear() <= 1) {
    return null
  }

  return date
}

export function formatDate(value) {
  const date = toDate(value)

  return date ? dateFormatter.format(date) : ''
}

export function formatTime(value) {
  const date = toDate(value)

  return date ? timeFormatter.format(date) : ''
}

export function formatFlightStatusValue(value) {
  if (typeof value === 'number') {
    return ['OnTime', 'Delayed', 'Cancelled', 'Diverted', 'Unknown'][value] ?? 'Unknown'
  }

  if (typeof value === 'string') {
    if (/^\d+$/.test(value)) {
      return formatFlightStatusValue(Number(value))
    }

    if (['OnTime', 'Delayed', 'Cancelled', 'Diverted', 'Unknown'].includes(value)) {
      return value
    }
  }

  return 'Unknown'
}
