import styles from './LoadingSpinner.module.css'

function LoadingSpinner() {
  return (
    <div className={styles.loading} role="status" aria-live="polite">
      <span className={styles.spinner} aria-hidden="true" />
      <span className={styles.label}>Searching...</span>
    </div>
  )
}

export default LoadingSpinner
