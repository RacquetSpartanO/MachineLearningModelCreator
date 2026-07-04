import pandas as pd
import numpy as np
from datetime import datetime, timedelta

# 1. Define the number of records
num_records = 5000

# 2. Generate synthetic data for 15 columns
data = {
    'Record_ID': np.arange(1, num_records + 1),
    'User_ID': np.random.randint(1000, 9999, size=num_records),
    'Transaction_Date': [datetime(2023, 1, 1) + timedelta(days=np.random.randint(0, 365)) for _ in range(num_records)],
    'Product_Category': np.random.choice(['Electronics', 'Clothing', 'Home', 'Beauty', 'Sports'], num_records),
    'Price': np.round(np.random.uniform(10.5, 500.0, size=num_records), 2),
    'Quantity': np.random.randint(1, 10, size=num_records),
    'Discount_Applied': np.random.choice([True, False], num_records, p=[0.3, 0.7]),
    'Customer_Rating': np.random.randint(1, 6, size=num_records),
    'Shipping_Cost': np.round(np.random.uniform(5.0, 50.0, size=num_records), 2),
    'Store_Location': np.random.choice(['New York', 'London', 'Tokyo', 'Paris', 'Berlin'], num_records),
    'Payment_Method': np.random.choice(['Credit Card', 'PayPal', 'Crypto', 'Bank Transfer'], num_records),
    'Is_Returned': np.random.choice([0, 1], num_records, p=[0.95, 0.05]),
    'Tax_Rate': np.full(num_records, 0.08),
    'Order_Priority': np.random.choice(['Low', 'Medium', 'High', 'Critical'], num_records),
    'Feedback_Score': np.random.normal(75, 15, size=num_records).clip(0, 100)
}

# 3. Create DataFrame
df = pd.DataFrame(data)

# 4. Export to CSV
file_name = "synthetic_data_5k.csv"
df.to_csv(file_name, index=False)

print(f"Success! Created '{file_name}' with {df.shape[0]} rows and {df.shape[1]} columns.")
