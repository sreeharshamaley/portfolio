import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Enquiry {
  id: number;
  name: string;
  email: string;
  company?: string | null;
  role?: string | null;
  type: string;
  subject?: string | null;
  message: string;
  status: string;
  emailNotificationStatus: string;
  createdAt: string;
}

export interface EnquiryCreate {
  name: string;
  email: string;
  company?: string;
  role?: string;
  type: string;
  subject?: string;
  message: string;
}

@Injectable({ providedIn: 'root' })
export class EnquiryService {
  private readonly baseUrl = environment.apiUrl + '/enquiries';

  constructor(private http: HttpClient) {}

  /** Public: submit a contact enquiry. Resolves only on a 2xx response. */
  submitEnquiry(payload: EnquiryCreate): Observable<Enquiry> {
    return this.http.post<Enquiry>(this.baseUrl, payload);
  }

  private adminHeaders(adminKey: string): HttpHeaders {
    return new HttpHeaders({ 'X-Admin-Key': adminKey });
  }

  /** Admin: list newest first, optionally filtered by type and status. */
  listEnquiries(adminKey: string, type?: string, status?: string): Observable<Enquiry[]> {
    const params: Record<string, string> = {};
    if (type) params['type'] = type;
    if (status) params['status'] = status;
    return this.http.get<Enquiry[]>(this.baseUrl, { headers: this.adminHeaders(adminKey), params });
  }

  /** Admin: set status to New, Read or Archived. */
  updateStatus(adminKey: string, id: number, status: string): Observable<Enquiry> {
    return this.http.patch<Enquiry>(`${this.baseUrl}/${id}/status`, { status }, { headers: this.adminHeaders(adminKey) });
  }

  /** Admin: delete one enquiry. */
  deleteEnquiry(adminKey: string, id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`, { headers: this.adminHeaders(adminKey) });
  }
}
