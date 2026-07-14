/**
 * Central place that reads environment variables into a typed config object.
 * Fails fast on missing secrets so the service never starts half-configured.
 */
export interface AppConfig {
  port: number;
  corsOrigin: string;
  mongoUri: string;
  jwtSecret: string;
  jwtExpiresIn: string;
  simulationServiceUrl: string;
  internalToken: string;
}

function required(name: string): string {
  const value = process.env[name];
  if (!value || value.trim() === '') {
    throw new Error(`Missing required environment variable: ${name}`);
  }
  return value;
}

export default (): AppConfig => ({
  port: parseInt(process.env.PORT ?? '3000', 10),
  corsOrigin: process.env.CORS_ORIGIN ?? 'http://localhost:5173',
  mongoUri: process.env.MONGODB_URI ?? 'mongodb://localhost:27017/phishsim',
  jwtSecret: required('JWT_SECRET'),
  jwtExpiresIn: process.env.JWT_EXPIRES_IN ?? '1h',
  simulationServiceUrl: process.env.SIMULATION_SERVICE_URL ?? 'http://localhost:5080',
  internalToken: required('INTERNAL_TOKEN'),
});
