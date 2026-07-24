import './styles/globals.css'
import SearchForm from './components/SearchForm/SearchForm.jsx'
import FlightCard from './components/FlightCard/FlightCard.jsx'
import ErrorMessage from './components/ErrorMessage/ErrorMessage.jsx'
import LoadingSpinner from './components/LoadingSpinner/LoadingSpinner.jsx'
import { useFlightStatus } from './hooks/useFlightStatus.js'

function App() {
  const { status, data, error, search } = useFlightStatus()
  const isLoading = status === 'loading'
  const isSuccess = status === 'success'
  const isError = status === 'error'
  const flight = data?.flight ?? data
  const responseMessage = flight?.message ?? flight?.Message
  const issue = isError ? error : responseMessage ? { message: responseMessage } : null

  return (
    <main className="app-shell">
      <div className="app-shell__background" aria-hidden="true" />
      <section className="page-container">
        <header className="hero">
          <p className="hero__eyebrow">Flight Status</p>
          <h1 className="hero__title">Track flights in a calm, modern workspace</h1>
          <p className="hero__subtitle">
            Search-ready layout for airline status updates, designed to stay clear
            and responsive from desktop to mobile.
          </p>
        </header>

        <section className="layout-shell" aria-label="Application layout">
          <div className="panel panel--primary">
            <div className="panel__header">
              <p className="panel__label">Search</p>
              <h2 className="panel__title">Flight lookup</h2>
            </div>
            <SearchForm onSearch={search} loading={isLoading} />
          </div>

          <div className="panel panel--secondary">
            <div className="panel__header">
              <p className="panel__label">Results</p>
              <h2 className="panel__title">Status summary</h2>
            </div>

            {isLoading ? <LoadingSpinner /> : null}
            {issue ? <ErrorMessage error={issue} /> : null}
            {isSuccess ? <FlightCard flight={flight} /> : null}
            {status === 'idle' ? <FlightCard /> : null}
          </div>
        </section>
      </section>
    </main>
  )
}

export default App
