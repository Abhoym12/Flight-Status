import styles from './ErrorMessage.module.css'

function getFriendlyMessage(error) {
  if (!error) {
    return 'We could not load flight status right now. Please try again.'
  }

  if (error.name === 'AbortError') {
    return 'The request was canceled before it finished.'
  }

  if (error.message) {
    return error.message
  }

  return 'Something went wrong while loading flight status. Please try again in a moment.'
}

function ErrorMessage({ error }) {
  return (
    <div className={styles.message} role="alert" aria-live="polite">
      <p className={styles.title}>Unable to load flight status</p>
      <p className={styles.body}>{getFriendlyMessage(error)}</p>
    </div>
  )
}

export default ErrorMessage
