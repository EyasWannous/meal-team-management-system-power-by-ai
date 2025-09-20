from sqlalchemy import create_engine
from sqlalchemy.orm import sessionmaker
import uuid
from passlib.context import CryptContext
from models import ApiKey, AdminUser
from dotenv import load_dotenv
import os

# Load environment variables
load_dotenv()

# Database setup
DATABASE_URL = os.getenv("DATABASE_URL", "sqlite:///data/kobo_config.db")
engine = create_engine(DATABASE_URL, connect_args={"check_same_thread": False})
SessionLocal = sessionmaker(autocommit=False, autoflush=False, bind=engine)

# Password hashing
pwd_context = CryptContext(schemes=["bcrypt"], deprecated="auto")

# DB Dependency
def get_db():
    db = SessionLocal()
    try:
        yield db
    finally:
        db.close()

# Seed initial data
def seed_initial_data():
    db = SessionLocal()
    try:
        # Seed API key if none exists
        if not db.query(ApiKey).first():
            initial_key = str(uuid.uuid4())
            db.add(ApiKey(key=initial_key))
            db.commit()
            print(f"Generated initial API key: {initial_key}")  # Log for setup; remove in prod

        # Seed admin user if none exists
        if not db.query(AdminUser).filter(AdminUser.username == "admin").first():
            hashed_password = pwd_context.hash("1q2w3E*")
            db.add(AdminUser(username="admin", hashed_password=hashed_password))
            db.commit()
            print("Seeded admin user: username=admin, password=1q2w3E*")
    finally:
        db.close()