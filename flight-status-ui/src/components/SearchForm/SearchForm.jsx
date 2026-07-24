import { useState } from 'react'
import styles from './SearchForm.module.css'

function SearchForm({ onSearch, loading = false }) {
  const [flightNumber, setFlightNumber] = useState('')
  const [date, setDate] = useState('')
  const [errors, setErrors] = useState({})
  const [submitted, setSubmitted] = useState(false)

  function validate(currentFlightNumber, currentDate) {
    const nextErrors = {}

    if (!currentFlightNumber.trim()) {
      nextErrors.flightNumber = 'Flight number is required.'
    }

    if (!currentDate) {
      nextErrors.date = 'Flight date is required.'
    }

    return nextErrors
  }

  function handleSubmit(event) {
    event.preventDefault()
    setSubmitted(true)

    const nextErrors = validate(flightNumber, date)
    setErrors(nextErrors)

    if (Object.keys(nextErrors).length > 0) {
      return
    }

    if (typeof onSearch === 'function') {
      onSearch(flightNumber.trim(), date)
    }
  }

  const showFlightNumberError = submitted && errors.flightNumber
  const showDateError = submitted && errors.date

  return (
    <form className={styles.form} onSubmit={handleSubmit} noValidate>
      <div className={styles.field}>
        <label className={styles.label} htmlFor="flight-number">
          Flight Number
        </label>
        <input
          className={styles.input}
          id="flight-number"
          name="flightNumber"
          type="text"
          value={flightNumber}
          onChange={(event) => setFlightNumber(event.target.value)}
          aria-invalid={showFlightNumberError ? 'true' : 'false'}
          aria-describedby={showFlightNumberError ? 'flight-number-error' : undefined}
          placeholder="e.g. AI-101"
        />
        {showFlightNumberError ? (
          <p className={styles.error} id="flight-number-error">
            {errors.flightNumber}
          </p>
        ) : null}
      </div>

      <div className={styles.field}>
        <label className={styles.label} htmlFor="flight-date">
          Flight Date
        </label>
        <input
          className={styles.input}
          id="flight-date"
          name="flightDate"
          type="date"
          value={date}
          onChange={(event) => setDate(event.target.value)}
          aria-invalid={showDateError ? 'true' : 'false'}
          aria-describedby={showDateError ? 'flight-date-error' : undefined}
        />
        {showDateError ? (
          <p className={styles.error} id="flight-date-error">
            {errors.date}
          </p>
        ) : null}
      </div>

      <button className={styles.button} type="submit" disabled={loading}>
        {loading ? 'Searching...' : 'Search'}
      </button>
    </form>
  )
}

export default SearchForm
