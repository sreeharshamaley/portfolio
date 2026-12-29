import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EnquiryService } from '../services/enquiry.service';

interface CaseStudy {
  title: string;
  industry: string;
  points: string[];
}

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent {
  // Domino tiles: each one topples, knocking the next, then all stand up.
  dominoes = ['Backlog', 'Sprint plan', 'User story', 'Standup', 'Build', 'UAT', 'Review', 'Release'];

  activeTab = 'Business Analysis';

  skills: Record<string, string[]> = {
    'Business Analysis': ['Requirements gathering and elicitation', 'User stories and acceptance criteria', 'BRD, FRD and PRD', 'Process mapping and workflow analysis', 'As-Is / To-Be analysis', 'Gap and impact analysis', 'UAT and requirement traceability'],
    'Data & SQL': ['SQL and Microsoft SQL Server', 'SSMS', 'Data validation and reconciliation', 'Data mapping and data quality', 'Joins, subqueries and aggregations', 'Root cause analysis'],
    'API & Integration': ['REST APIs', 'API analysis and testing', 'Postman', 'JSON request and response validation', 'Third-party integrations', 'Authentication and authorization'],
    'Agile & Tools': ['Agile and Scrum', 'Sprint planning and backlog management', 'Jira and Confluence', 'Figma', 'Power BI and Tableau', 'Excel']
  };

  caseStudies: CaseStudy[] = [
    {
      title: 'Medical Record Retrieval System',
      industry: 'US Healthcare',
      points: [
        'Documented end-to-end medical record retrieval workflows connecting record requestors with healthcare providers.',
        'Defined requirements for request lifecycle, provider fulfilment, document exchange, billing and secure record delivery.',
        'Worked on payment gateway integration covering provider fees, platform fees, invoicing and payment processing.',
        'Analysed HIPAA-focused workflows, REST APIs and database processes, using SQL to validate business rules and trace transactions.'
      ]
    },
    {
      title: 'Life Care Planning Platform',
      industry: 'Healthcare / Legal Technology',
      points: [
        'Analysed Life Care Planning workflows across case setup, medical records, survey, evaluation, future needs, costing, conclusion, exhibits and final review.',
        'Defined requirements for AI-assisted medical record processing: bulk ZIP uploads, OCR text extraction, document merging and splitting, and AI-generated summaries.',
        'Translated clinical and operational requirements into configurable application functionality and business rules.',
        'Supported UAT, defect analysis and data validation for care needs and cost-projection workflows.'
      ]
    },
    {
      title: 'Supplier Quality Audit Platform',
      industry: 'Manufacturing / Quality Management',
      points: [
        'Documented supplier quality workflows covering process audits, parts audits, incoming inspections, non-conformances and CAPA.',
        'Defined business rules for standardised process audit checklists, part-dependent audit parameters and sample-based parts audits.',
        'Validated audit, inspection, defect and CAPA data with SQL, reconciling application results with database records and analytics.',
        'Supported UAT and release validation for quality KPIs including PPM, compliance, Pareto trends and defect distributions.'
      ]
    },
    {
      title: 'PRAGATI - Stage-Gate Project Management Software',
      industry: 'Generic Pharmaceutical R&D',
      points: [
        'Business Analyst for a stage-gate product portfolio and lifecycle management platform for generic pharma R&D.',
        'Led requirement documentation, functional specifications and QA validation across stages and gates.',
        'Worked on worklists, budgeting, clinical trials, change control, monitor and the AI engine.',
        'Built the feasibility NPV calculator requirements: base amount plus yearly growth to auto-calculate cash flows, discounting and NPV.'
      ]
    }
  ];

  // Contact form
  form = { name: '', email: '', company: '', role: '', type: 'Job', subject: '', message: '' };
  formState: 'idle' | 'sending' | 'success' | 'error' = 'idle';
  formError = '';

  // Email copy: only show "Copied" after the copy is verified.
  email = 'msreeharsha4@gmail.com';
  copyState = '';

  constructor(private enquiryService: EnquiryService) {}

  async copyEmail(): Promise<void> {
    this.copyState = '';
    try {
      await navigator.clipboard.writeText(this.email);
      // Verify the copy actually landed before saying so.
      const readBack = await navigator.clipboard.readText();
      this.copyState = readBack === this.email ? 'Copied' : 'Selected - long-press to copy';
    } catch {
      // Clipboard blocked: select the address so the visitor can copy it.
      const input = document.getElementById('email-address') as HTMLInputElement | null;
      if (input) {
        input.focus();
        input.select();
      }
      this.copyState = 'Selected - long-press to copy';
    }
  }

  submitForm(): void {
    if (!this.form.name.trim() || !this.form.email.trim() || !this.form.message.trim()) {
      this.formState = 'error';
      this.formError = 'Please fill in your name, email and message.';
      return;
    }
    this.formState = 'sending';
    this.formError = '';
    this.enquiryService.submitEnquiry({ ...this.form }).subscribe({
      next: () => {
        // Success is shown only after a 2xx response from the API.
        this.formState = 'success';
        this.form = { name: '', email: '', company: '', role: '', type: 'Job', subject: '', message: '' };
      },
      error: () => {
        this.formState = 'error';
        this.formError = 'Sorry, your message could not be sent. Please try again or email me directly.';
      }
    });
  }
}
