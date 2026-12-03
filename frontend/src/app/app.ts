import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { ApiHealthService } from './core/api-health.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App implements OnInit {
  private readonly apiHealth = inject(ApiHealthService);
  protected readonly backendStatus = signal('Checking...');

  ngOnInit(): void {
    this.apiHealth.getHealth().subscribe({
      next: (health) => this.backendStatus.set(`Connected (${health.service})`),
      error: () => this.backendStatus.set('Unavailable'),
    });
  }
}
