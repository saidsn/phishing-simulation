import { Injectable, Logger } from '@nestjs/common';
import { HttpService } from '@nestjs/axios';
import { ConfigService } from '@nestjs/config';
import { firstValueFrom } from 'rxjs';

export interface SendResult {
  trackingUrl: string;
  sentAt: string;
}

@Injectable()
export class SimulationClient {
  private readonly logger = new Logger(SimulationClient.name);
  private readonly baseUrl: string;

  constructor(
    private readonly http: HttpService,
    config: ConfigService,
  ) {
    this.baseUrl = config.get<string>('simulationServiceUrl')!.replace(/\/$/, '');
  }

  async sendPhishingEmail(trackingId: string, targetEmail: string): Promise<SendResult> {
    const url = `${this.baseUrl}/api/simulation/send`;
    const response = await firstValueFrom(
      this.http.post<SendResult>(url, { trackingId, targetEmail }, { timeout: 10_000 }),
    );
    this.logger.log(`Simulation service accepted send for ${trackingId}`);
    return response.data;
  }
}
