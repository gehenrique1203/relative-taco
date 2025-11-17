# Collexa - Gerenciador de Coleções Personalizadas

Bem-vindo ao Collexa! Esta aplicação multiplataforma permite que você crie e gerencie coleções personalizadas de qualquer tipo, desde livros e filmes até moedas e selos.

Este `README.md` serve como um guia completo para a arquitetura do projeto, configuração do ambiente e próximos passos de desenvolvimento.

## Arquitetura e Decisões Técnicas

Para atender ao requisito de um desenvolvimento rápido, seguro e moderno, optamos por uma arquitetura baseada em **JavaScript/TypeScript** e na plataforma **Firebase**, organizada em um **monorepo**.

- **Monorepo:** O código é organizado em um único repositório usando `npm workspaces`. Isso facilita o compartilhamento de código (tipos, lógica de negócios, etc.) entre as diferentes partes da aplicação.
  - `packages/common`: Pacote compartilhado com tipos e interfaces TypeScript (ex: `Collection`, `Item`).
  - `packages/web`: Aplicação web desenvolvida com **Next.js** e **Tailwind CSS**.
  - `packages/mobile`: Aplicação mobile desenvolvida com **React Native (Expo)**.

- **Backend (Serverless):** Utilizamos a plataforma **Firebase** para uma arquitetura serverless, eliminando a necessidade de gerenciar um servidor backend.
  - **Firestore:** Banco de dados NoSQL em tempo real com suporte offline nativo. Os dados são armazenados localmente e sincronizados automaticamente quando há conexão.
  - **Firebase Authentication:** Solução completa para autenticação de usuários (Email/Senha, Google, etc.).
  - **Firebase Storage:** Armazenamento de arquivos, ideal para as imagens dos itens das coleções.

- **Frontend:**
  - **Web:** **Next.js** foi escolhido por sua performance, renderização híbrida (SSR/SSG) e excelente experiência de desenvolvimento.
  - **Mobile:** **React Native com Expo** foi escolhido para simplificar o desenvolvimento mobile, permitindo criar aplicações para iOS e Android a partir de uma única base de código e sem a necessidade de configurar o ambiente nativo.

---

## Tutorial de Configuração e Desenvolvimento

Siga os passos abaixo para configurar e executar o projeto em sua máquina local.

### 1. Pré-requisitos

- **Node.js** (versão 18 ou superior)
- **npm** (geralmente instalado com o Node.js)
- Uma conta no **Firebase** ([firebase.google.com](https://firebase.google.com/))

### 2. Configure o Projeto Firebase

1.  Acesse o [console do Firebase](https://console.firebase.google.com/).
2.  Clique em **"Adicionar projeto"** e siga as instruções para criar um novo projeto.
3.  No painel do seu projeto, configure os seguintes serviços:
    - **Authentication:** Vá para a aba "Authentication", clique em "Primeiros passos" e ative os provedores de login que desejar (ex: "E-mail/senha" e "Google").
    - **Firestore Database:** Vá para a aba "Firestore Database", clique em "Criar banco de dados", inicie em **modo de produção** e escolha a localização mais próxima.
    - **Storage:** Vá para a aba "Storage", clique em "Primeiros passos" e siga as instruções.

### 3. Obtenha as Chaves de Configuração do Firebase

1.  No painel do seu projeto Firebase, vá para as **Configurações do Projeto** (ícone de engrenagem).
2.  Na aba "Geral", role para baixo até a seção "Seus apps".
3.  Clique no ícone **`</>`** para registrar um novo aplicativo da web.
4.  Dê um nome ao aplicativo (ex: "Collexa Web") e clique em "Registrar app".
5.  O Firebase fornecerá um objeto de configuração `firebaseConfig`. **Copie esses valores.**

### 4. Configure as Variáveis de Ambiente

Você precisará preencher o objeto `firebaseConfig` em dois locais:

- **Para o projeto Web:**
  - Abra o arquivo `packages/web/src/lib/firebase.ts`.
  - Substitua os valores de placeholder (`YOUR_API_KEY`, `YOUR_PROJECT_ID`, etc.) pelas chaves que você copiou do Firebase.

- **Para o projeto Mobile:**
  - Abra o arquivo `packages/mobile/firebase.ts`.
  - Faça a mesma substituição com as mesmas chaves.

### 5. Instale as Dependências

Abra um terminal na raiz do projeto e execute o seguinte comando para instalar todas as dependências do monorepo:

```bash
npm install
```

### 6. Execute os Aplicativos

- **Para rodar a aplicação Web:**
  ```bash
  npm run web
  ```
  O site estará disponível em `http://localhost:3000`.

- **Para rodar a aplicação Mobile:**
  ```bash
  npm run mobile
  ```
  O Expo Dev Client será iniciado. Você pode escanear o QR code com o aplicativo **Expo Go** em seu celular (iOS ou Android) para rodar o app.

---

## Recomendações para Deploy

- **Web (Next.js):**
  - **Vercel (Recomendado):** A Vercel é a criadora do Next.js e oferece a melhor integração e performance. O deploy é feito conectando seu repositório Git.
  - **Netlify:** Uma excelente alternativa com um processo de deploy similar.
  - **Firebase Hosting:** Também é uma ótima opção, especialmente por já estar usando outros serviços do Firebase.

- **Mobile (React Native):**
  - O deploy de aplicativos mobile é feito através das lojas de aplicativos (Apple App Store e Google Play Store). O **Expo Application Services (EAS)** simplifica muito o processo de build e submissão para as lojas. Consulte a [documentação do EAS](https://docs.expo.dev/eas/) para mais detalhes.
