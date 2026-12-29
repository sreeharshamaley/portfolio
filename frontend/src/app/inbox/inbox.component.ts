import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Enquiry, EnquiryService } from '../services/enquiry.service';

@Component({
  selector: 'app-inbox',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inbox.component.html',
  styleUrl: './inbox.component.css'
})
export class InboxComponent implements OnInit {
  adminKey = '';
  unlocked = false;
  loading = false;
  error = '';
  enquiries: Enquiry[] = [];

  ngOnInit(): void {
    const saved = sessionStorage.getItem('portfolio-admin-key');
    if (saved) {
      this.adminKey = saved;
      this.unlocked = true;
      this.load();
    }
  }

  typeFilter = '';
  statusFilter = '';

  readonly types = ['', 'Job', 'Project', 'General'];
  readonly statuses = ['', 'New', 'Read', 'Archived'];

  constructor(private enquiryService: EnquiryService) {}

  unlock(): void {
    if (!this.adminKey.trim()) return;
    sessionStorage.setItem('portfolio-admin-key', this.adminKey);
    this.unlocked = true;
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.enquiryService.listEnquiries(this.adminKey, this.typeFilter || undefined, this.statusFilter || undefined).subscribe({
      next: (items) => { this.enquiries = items; this.loading = false; },
      error: () => { this.loading = false; this.error = 'Could not load the inbox. Check the admin key and that the API is running.'; }
    });
  }

  countFor(type: string, status: string): number {
    return this.enquiries.filter(e =>
      (!type || e.type === type) && (!status || e.status === status)).length;
  }

  setStatus(enquiry: Enquiry, status: string): void {
    this.enquiryService.updateStatus(this.adminKey, enquiry.id, status).subscribe({
      next: (updated) => { enquiry.status = updated.status; },
      error: () => { this.error = 'Could not update that enquiry. Please try again.'; }
    });
  }

  delete(enquiry: Enquiry): void {
    if (!confirm(`Delete the enquiry from ${enquiry.name}?`)) return;
    this.enquiryService.deleteEnquiry(this.adminKey, enquiry.id).subscribe({
      next: () => { this.enquiries = this.enquiries.filter(e => e.id !== enquiry.id); },
      error: () => { this.error = 'Could not delete that enquiry. Please try again.'; }
    });
  }

  lock(): void {
    sessionStorage.removeItem('portfolio-admin-key');
    this.adminKey = '';
    this.unlocked = false;
    this.enquiries = [];
  }
}
