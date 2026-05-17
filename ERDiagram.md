# ER Diagram

```mermaid
erDiagram
    User ||--o{ Appointment : creates
    Patient ||--o{ Appointment : has
    Doctor ||--o{ Appointment : sees
    Patient ||--o{ Billing : receives
    Patient ||--o{ MedicalRecord : owns
    Doctor ||--o{ MedicalRecord : prepares
    Patient ||--o{ Billing : is_billed_for
```

## Entity Relationships

- `User` manages authentication and role control.
- `Patient` stores personal details, appointments, billings, and records.
- `Doctor` stores specialty and schedule associations.
- `Appointment` links patients and doctors.
- `Billing` tracks invoice amounts and payment status.
- `MedicalRecord` captures diagnosis, treatment, and notes.
