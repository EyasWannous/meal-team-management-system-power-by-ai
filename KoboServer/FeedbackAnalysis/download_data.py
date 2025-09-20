import nltk

print("Starting NLTK download process...")
packages = ['stopwords', 'punkt', 'punkt_tab']
for package in packages:
    print(f"Downloading '{package}'...")
    nltk.download(package)

print("\nAll packages downloaded successfully!")