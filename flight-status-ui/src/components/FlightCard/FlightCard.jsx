import StatusBadge from '../StatusBadge/StatusBadge.jsx'
import { formatDate, formatFlightStatusValue, formatTime } from '../../utils/formatters.js'
import styles from './FlightCard.module.css'

function FlightCard({ flight }) {
  if (!flight) {
    return (
      <article className={styles.card}>
        <p className={styles.empty}>Flight details will appear here.</p>
      </article>
    )
  }

  const {
    flightNumber: camelFlightNumber,
    FlightNumber: pascalFlightNumber,
    provider,
    Provider,
    scheduledDeparture: camelScheduledDeparture,
    ScheduledDeparture: pascalScheduledDeparture,
    scheduledArrival: camelScheduledArrival,
    ScheduledArrival: pascalScheduledArrival,
    actualDeparture: camelActualDeparture,
    ActualDeparture: pascalActualDeparture,
    actualArrival: camelActualArrival,
    ActualArrival: pascalActualArrival,
    status: camelStatus,
    Status: pascalStatus,
    gate: camelGate,
    Gate: pascalGate,
    terminal: camelTerminal,
    Terminal: pascalTerminal,
    delayReason: camelDelayReason,
    DelayReason: pascalDelayReason,
    message: camelMessage,
    Message: pascalMessage,
  } = flight

  const flightNumber = camelFlightNumber ?? pascalFlightNumber
  const displayProvider = provider ?? Provider
  const scheduledDeparture = camelScheduledDeparture ?? pascalScheduledDeparture
  const scheduledArrival = camelScheduledArrival ?? pascalScheduledArrival
  const actualDeparture = camelActualDeparture ?? pascalActualDeparture
  const actualArrival = camelActualArrival ?? pascalActualArrival
  const displayStatus = formatFlightStatusValue(camelStatus ?? pascalStatus)
  const gate = camelGate ?? pascalGate
  const terminal = camelTerminal ?? pascalTerminal
  const delayReason = camelDelayReason ?? pascalDelayReason
  const message = camelMessage ?? pascalMessage

  const hasVisibleDetails =
    Boolean(flightNumber) ||
    Boolean(displayProvider) ||
    Boolean(scheduledDeparture) ||
    Boolean(scheduledArrival) ||
    Boolean(actualDeparture) ||
    Boolean(actualArrival) ||
    Boolean(gate) ||
    Boolean(terminal) ||
    Boolean(delayReason)

  if (!hasVisibleDetails && message) {
    return null
  }

  const formatDateTime = (value) => {
    const datePart = formatDate(value)
    const timePart = formatTime(value)

    if (!datePart && !timePart) {
      return ''
    }

    return [datePart, timePart].filter(Boolean).join(' ')
  }

  return (
    <article className={styles.card} aria-label={`Flight ${flightNumber ?? ''}`.trim()}>
      <header className={styles.header}>
        {flightNumber ? (
          <div>
            <p className={styles.label}>Flight Number</p>
            <h3 className={styles.flightNumber}>{flightNumber}</h3>
          </div>
        ) : (
          <div>
            <p className={styles.label}>Flight Details</p>
            <h3 className={styles.flightNumber}>Status overview</h3>
          </div>
        )}
        <StatusBadge status={displayStatus} />
      </header>

      <dl className={styles.grid}>
        {displayProvider ? (
          <div className={styles.item}>
            <dt className={styles.term}>Provider</dt>
            <dd className={styles.value}>{displayProvider}</dd>
          </div>
        ) : null}

        {scheduledDeparture ? (
          <div className={styles.item}>
            <dt className={styles.term}>Scheduled Departure</dt>
            <dd className={styles.value}>{formatDateTime(scheduledDeparture)}</dd>
          </div>
        ) : null}

        {scheduledArrival ? (
          <div className={styles.item}>
            <dt className={styles.term}>Scheduled Arrival</dt>
            <dd className={styles.value}>{formatDateTime(scheduledArrival)}</dd>
          </div>
        ) : null}

        {actualDeparture ? (
          <div className={styles.item}>
            <dt className={styles.term}>Actual Departure</dt>
            <dd className={styles.value}>{formatDateTime(actualDeparture)}</dd>
          </div>
        ) : null}

        {actualArrival ? (
          <div className={styles.item}>
            <dt className={styles.term}>Actual Arrival</dt>
            <dd className={styles.value}>{formatDateTime(actualArrival)}</dd>
          </div>
        ) : null}

        {gate ? (
          <div className={styles.item}>
            <dt className={styles.term}>Gate</dt>
            <dd className={styles.value}>{gate}</dd>
          </div>
        ) : null}

        {terminal ? (
          <div className={styles.item}>
            <dt className={styles.term}>Terminal</dt>
            <dd className={styles.value}>{terminal}</dd>
          </div>
        ) : null}

        {delayReason ? (
          <div className={styles.item}>
            <dt className={styles.term}>Delay Reason</dt>
            <dd className={styles.value}>{delayReason}</dd>
          </div>
        ) : null}
      </dl>
    </article>
  )
}

export default FlightCard
