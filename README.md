# Super Simple AWS Lambda Function Harness

A stupidly simple C# AWS Lambda function project. Demonstrating what's needed and how you can deploy a Lambda to AWS.

## Prerequisites

- .NET 10.0+
- AWS CLI (for local deployment)

## Project Structure

```
.
├── AwsLambda.slnx              # Solution file
├── AwsLambda.Function/         # Lambda function project
│   ├── Function.cs             # Lambda handler
│   └── AwsLambda.Function.csproj
├── .github/workflows/          # CI/CD pipeline
│   └── deploy.yml
├── .vscode/                    # VS Code tasks
│   └── tasks.json
└── publish/                    # Build output (created on publish)
```

## Local Development

### Build
```bash
dotnet build
```

### Run VS Code Tasks
`Cmd+Shift+P` → "Tasks: Run Task" → select task:

- **Build** - Compile in Release mode
- **Publish** - Publish to `./publish` folder
- **Package Lambda** - Create `function.zip` for deployment
- **Build & Package** - All-in-one build

### Manual Commands
```bash
dotnet publish --configuration Release --output ./publish
cd publish && zip -r ../function.zip .
```

## Deploy to AWS

### Option 1: GitHub Actions (Recommended)
1. Set `AWS_ROLE_ARN` secret in GitHub repo settings
2. Push to `main` branch or trigger manually

### Option 2: AWS CLI
```bash
aws lambda update-function-code \
  --function-name YourFunctionName \
  --zip-file fileb://function.zip \
  --publish
```

### Handler Configuration
When creating/updating Lambda, set:
- **Runtime**: .NET 10
- **Handler**: `AwsLambda.Function::Function.FunctionHandler`

## GitHub Pipeline

The workflow (`.github/workflows/deploy.yml`) deploys on push to `main` or manual trigger. Requires:

- `AWS_ROLE_ARN` variable with permissions to update Lambda function
