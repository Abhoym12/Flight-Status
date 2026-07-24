import { useState } from 'react'
import { fetchFlightStatus } from '../api/flightStatusApi.js'

export function useFlightStatus() {
  const [status, setStatus] = useState('idle')
  const [data, setData] = useState(null)
  const [error, setError] = useState(null)

  async function search(flightNumber, date) {
    setStatus('loading')
    setData(null)
    setError(null)

    try {
      const result = await fetchFlightStatus(flightNumber, date)
      setData(result)
      setStatus('success')
      return result
    } catch (caughtError) {
      setError(caughtError)
      setStatus('error')
      return null
    }
  }

  return {
    status,
    data,
    error,
    search,
  }
}

export default useFlightStatus
