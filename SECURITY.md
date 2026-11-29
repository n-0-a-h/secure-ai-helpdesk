# Security Policy

This is a learning project, but security issues are taken seriously.

## Reporting a vulnerability
Please open a **private** report using GitHub's "Report a vulnerability" button under the Security tab. Do not open a public issue for security problems.

## Practices in this project
- Passwords hashed with BCrypt; JWTs are short-lived
- Role-based access control and audit logging
- Rate limiting and account lockout
- Secrets kept out of Git (`.env`, Kubernetes Secrets, GitHub Secrets)
- Automated scanning: CodeQL, Trivy, OWASP ZAP, Dependabot

_The full OWASP Top 10 mapping is in the README._
