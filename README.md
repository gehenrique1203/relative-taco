# FocusPulse

FocusPulse is a modern, cross-platform to-do list application designed for productivity enthusiasts. It's built with a distributed architecture based on microservices, messaging, and real-time productivity dashboards. This project serves as a commercial product, a practical study of distributed software architecture, and a potential SaaS platform.

## 1. Product Vision

The goal of FocusPulse is to provide a seamless and insightful task management experience. Unlike monolithic to-do apps, FocusPulse leverages a microservices architecture to deliver resilience, scalability, and a clear separation of concerns, allowing for rapid feature development and integration.

- **Core Functionality**: A simple and fast to-do list available on Web and Mobile.
- **Key Differentiator**: A personal productivity dashboard that provides insights into your work habits, helping you understand and improve your focus.
- **Target Audience**: Students, freelancers, and professionals who want to not only manage their tasks but also improve their productivity through data-driven insights.

## 2. Architectural Decisions

This project is built on a set of modern technologies and architectural patterns chosen to ensure scalability, maintainability, and a clean separation of concerns.

- **Backend**: C# with .NET 8, following the principles of **Clean Architecture** and **SOLID**. Each microservice is built using ASP.NET Core.
- **Frontend (Planned)**:
  - **Web**: React (with PWA support for offline capabilities).
  - **Mobile**: Flutter.
- **Database**: **PostgreSQL**, a powerful open-source object-relational database system.
- **Messaging**: **RabbitMQ** is used as the message broker to enable asynchronous communication between microservices. This is crucial for decoupling services and ensuring resilience. For example, when a task is completed, the `Task Service` publishes an event, which is consumed by the `Analytics Service` to update the user's dashboard.
- **Caching**: **Redis** is used for caching frequently accessed data, reducing database load and improving response times. For instance, user profiles or session data can be cached.
- **Containerization**: **Docker** and **Docker Compose** are used to containerize each service, ensuring a consistent and isolated development environment that can be easily deployed to production.
- **API Gateway**: A dedicated API Gateway will be the single entry point for all client requests, routing them to the appropriate microservice. This simplifies the client-side implementation and adds a layer of security.
- **Observability**: Logging will be structured, and services will be prepared for integration with tools like Grafana for monitoring and visualization.

## 3. How to Run the Project

This project is configured to run with Docker. Make sure you have Docker and Docker Compose installed on your machine.

1. **Clone the repository**:
   ```bash
   git clone <repository-url>
   cd FocusPulse
   ```

2. **Build and run the services**:
   ```bash
   docker-compose up --build
   ```

This command will build the Docker images for each microservice and start the necessary containers (services, databases, RabbitMQ, etc.).

Once the services are running, you can access the API endpoints. The API Gateway will be available at `http://localhost:8000`.

---

*This document will be updated as the project evolves.*
