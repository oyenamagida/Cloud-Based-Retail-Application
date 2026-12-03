# ABC Retail – Cloud-Based Retail Management System

A cloud-based retail management application developed for ABC Retail to modernise product information management, order processing and document storage using Microsoft Azure services.

## Overview

The ABC Retail Cloud Solution addresses the challenges of managing increasing volumes of customer, product and order information through traditional on-premises infrastructure.

The application integrates multiple Azure cloud services to provide scalable storage, reliable message handling, centralised data management and serverless processing. It supports the storage and retrieval of customer profiles, product information, multimedia content, order-related messages and business documents.

The solution also explores cloud architecture improvements, including event-driven processing, database replication and alternative Azure service configurations to support reliability, scalability and cost-effectiveness.

## Key Features

- **Customer and Product Management:** Store customer profiles and product-related information using Azure Table Storage.
- **Multimedia Storage:** Upload, store, retrieve and display product images and other multimedia content using Azure Blob Storage.
- **Order Processing:** Use Azure Queue Storage to manage order-processing and inventory-related messages.
- **Document Management:** Store and retrieve business documents and dummy contracts using Azure Files.
- **Serverless Processing:** Integrate Azure Functions to perform storage operations and separate application functionality from the main web application.
- **Event-Driven Architecture:** Explore Azure Event Hubs and Azure Service Bus to support event processing and improve communication between application components.
- **Centralised Database:** Use Azure SQL Database to manage customer, product and order information.
- **Database Replication:** Configure a database replica in a separate Azure region to support availability and business continuity.
- **Cloud Deployment:** Deploy the web application using Azure App Service.
- **Cloud Architecture Evaluation:** Assess Azure technology choices, hosting models and alternative services based on application requirements.

## Technology Stack

| **Category** | **Technologies** |
| ------------ | ---------------- |
| Cloud Platform | Microsoft Azure |
| Application | Web Application, Microsoft Visual Studio |
| Storage | Azure Table Storage, Azure Blob Storage, Azure Queue Storage, Azure Files |
| Serverless Computing | Azure Functions |
| Messaging | Azure Queue Storage, Azure Service Bus, Azure Event Hubs |
| Database | Azure SQL Database |
| Hosting | Azure App Service |
| Development | C#, .NET (where applicable) |
| Version Control | Git, GitHub |

## Architecture

The solution follows a cloud-oriented architecture that uses specialised Azure services for different application responsibilities.

The main components include:

- **Application Layer:** Provides the web interface and controls for interacting with cloud resources.
- **Storage Layer:** Uses Azure Tables, Blob Storage, Queue Storage and Azure Files to manage different categories of application data.
- **Serverless Layer:** Azure Functions handles operations involving the various storage services.
- **Messaging Layer:** Azure messaging services support asynchronous communication and event processing.
- **Database Layer:** Azure SQL Database provides centralised relational storage for customer, product and order information.
- **Hosting Layer:** Azure App Service hosts the deployed web application.

## Getting Started

### Prerequisites

- Microsoft Visual Studio
- Microsoft Azure account with an active subscription
- Azure Storage account
- Azure SQL Database
- Azure App Service
- Git
- GitHub account

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/YOUR_USERNAME/YOUR_REPOSITORY.git
   ```

2. Open the solution in Microsoft Visual Studio.
3. Configure the required Azure connection strings and application settings.
4. Ensure the required Azure Storage resources and database have been created.
5. Build and run the application locally.

### Azure Deployment

The application is designed for deployment using Azure App Service.

Deployment requires:

- Configuring the Azure App Service.
- Connecting the application to the required Azure resources.
- Configuring production connection strings and application settings.
- Publishing the application to the Azure environment.
- Verifying that the deployed application can successfully access its cloud services.

## Testing

Testing focuses on verifying the application's interaction with Azure services and ensuring that cloud resources are accessible through the web application.

Key testing areas include:

- Uploading and retrieving customer and product records.
- Uploading and displaying multimedia content through Blob Storage.
- Writing and retrieving messages from Azure Queues.
- Uploading and downloading documents through Azure Files.
- Verifying Azure Functions and their storage operations.
- Testing database connectivity and data operations.
- Verifying the deployed application in the Azure App Service environment.

## Project Context

**Institution:** The Independent Institute of Education (IIE)  
**Module:** Cloud Development B (CLDV6212)  
**Project Type:** Individual Academic Project  
**Year:** 2025/2026

## Author

Developed as part of my cloud development studies, with a focus on Microsoft Azure, cloud storage solutions, serverless computing, messaging services, database management and cloud application deployment.
