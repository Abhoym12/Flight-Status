import styles from './StatusBadge.module.css'

function StatusBadge({ status = 'Unknown' }) {
  const normalizedStatus = ['OnTime', 'Delayed', 'Cancelled', 'Diverted'].includes(status)
    ? status
    : 'Unknown'

  return (
    <span className={`${styles.badge} ${styles[normalizedStatus]}`}>
      {normalizedStatus}
    </span>
  )
}

export default StatusBadge
