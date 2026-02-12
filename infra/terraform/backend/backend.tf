terraform {
  backend "s3" {
    bucket         = "ai-devops-tf-state-mahesh-001"
    key            = "eks/terraform.tfstate"
    region         = "ap-south-1"
    dynamodb_table = "terraform-locks"
    encrypt        = true
  }
}