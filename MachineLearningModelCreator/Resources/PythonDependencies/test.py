import pandas as pd
import numpy as np
import traceback
import matplotlib.pyplot as plt
import seaborn as sns
import sys
from sklearn.preprocessing import QuantileTransformer, StandardScaler, PolynomialFeatures, OneHotEncoder, OrdinalEncoder, LabelEncoder, MinMaxScaler, RobustScaler
from sklearn.linear_model import LogisticRegression, LinearRegression
from sklearn.neighbors import KNeighborsClassifier, KNeighborsRegressor
from sklearn.compose import ColumnTransformer
from sklearn.pipeline import Pipeline
from sklearn.model_selection import GridSearchCV
from sklearn.metrics import precision_score, recall_score, make_scorer
import joblib

#Function to build the model and dump a .pkl file
def Build_Model():
	QT = QuantileTransformer(n_quantiles = 20)
	SS = StandardScaler()
	PF = PolynomialFeatures()
	OHE = OneHotEncoder(sparse_output=False)
	OE = OrdinalEncoder()
	LE = LabelEncoder()
	MMS = MinMaxScaler()
	RS = RobustScaler()

	base_Data = pd.DataFrame(pd.read_csv(sys.argv[1]))
	X = base_Data[sys.argv[4].split(",")]
	Y = base_Data[sys.argv[3]]

	if (sys.argv[2] == "Linear Regression"):
		alg = LinearRegression()
	elif (sys.argv[2] == "Logistic Regression"):
		alg = LogisticRegression()
	elif (sys.argv[2] == "K Nearest Neighbor Classifier"):
		alg = KNeighborsClassifier(n_neighbors = 20)
	elif (sys.argv[2] == "K Nearest Neighbor Regressor"):
		alg = KNeighborsRegressor()

	active_transformers = []
	if (sys.argv[5] != "EMPTY"):
		active_transformers.append(("StSc", SS, sys.argv[5].split(",")))
	if (sys.argv[6] != "EMPTY"):
		active_transformers.append(("MiMaSc", MMS, sys.argv[6].split(",")))
	if (sys.argv[7] != "EMPTY"):
		active_transformers.append(("RoSc", RS, sys.argv[7].split(",")))
	if (sys.argv[8] != "EMPTY"):
		active_transformers.append(("OnHoEn", OHE, sys.argv[8].split(",")))
	if (sys.argv[9] != "EMPTY"):
		active_transformers.append(("OrEn", OE, sys.argv[9].split(",")))
	if (sys.argv[10] != "EMPTY"):
		active_transformers.append(("PoFe", PF, sys.argv[11].split(",")))
	if (sys.argv[11] != "EMPTY"):
		active_transformers.append(("QuTr", QT, sys.argv[12].split(",")))

	Preprocessor = ColumnTransformer(
		transformers=active_transformers,
		remainder = 'passthrough'
	)
	pipe = Pipeline([
		('scale', Preprocessor),
		('model', alg)
	])

	model = pipe.fit(X,Y)

	joblib.dump(model, r"D:\College\Learning\MachineLearningModelCreator\DataSets\model.pkl")


	#to evaluate model with GridSearchCV
	def GridSearch():
		QT = QuantileTransformer(n_quantiles = 20)
		SS = StandardScaler()
		PF = PolynomialFeatures()
		OHE = OneHotEncoder(sparse_output=False)
		OE = OrdinalEncoder()
		LE = LabelEncoder()
		MMS = MinMaxScaler()
		RS = RobustScaler()

		base_Data = pd.DataFrame(pd.read_csv(sys.argv[1]))
		X = base_Data[sys.argv[4].split(",")]
		Y = base_Data[sys.argv[3]]

		if (sys.argv[2] == "Linear Regression"):
			alg = LinearRegression()
		elif (sys.argv[2] == "Logistic Regression"):
			alg = LogisticRegression()
		elif (sys.argv[2] == "K Nearest Neighbor Classifier"):
			alg = KNeighborsClassifier(n_neighbors = 20)
		elif (sys.argv[2] == "K Nearest Neighbor Regressor"):
			alg = KNeighborsRegressor()

		active_transformers = []
		if (sys.argv[5] != "EMPTY"):
			active_transformers.append(("StSc", SS, sys.argv[5].split(",")))
		if (sys.argv[6] != "EMPTY"):
			active_transformers.append(("MiMaSc", MMS, sys.argv[6].split(",")))
		if (sys.argv[7] != "EMPTY"):
			active_transformers.append(("RoSc", RS, sys.argv[7].split(",")))
		if (sys.argv[8] != "EMPTY"):
			active_transformers.append(("OnHoEn", OHE, sys.argv[8].split(",")))
		if (sys.argv[9] != "EMPTY"):
			active_transformers.append(("OrEn", OE, sys.argv[9].split(",")))
		if (sys.argv[11] != "EMPTY"):
			active_transformers.append(("PoFe", PF, sys.argv[10].split(",")))
		if (sys.argv[12] != "EMPTY"):
			active_transformers.append(("QuTr", QT, sys.argv[11].split(",")))

		Preprocessor = ColumnTransformer(
			transformers=active_transformers,
			remainder = 'passthrough'
		)
		pipe = Pipeline([
			('scale', Preprocessor),
			('model', alg)
		])

		score_val = {}
		refit_val = ''
		cv_val = 0;

		gridcv = GridSearchCV(
			estimator = pipe,
			scoring = score_val,
			refit = refit_val,
			cv = cv_val,
			n_jobs = -1
		)
		model = gridcv.fit(X,Y)
		results = model.cv_results_
		pd.DataFrame(results)



try:
	if (sys.argv[12] == "BUILD"):
		Build_Model()
	elif (sys.argv[12] == "GRIDSEARCH"):
		GridSearch()
	elif (sys.argv[12] == "PAIRPLOT"):
		base_Data = pd.DataFrame(pd.read_csv(sys.argv[1]))
		plot = sns.pairplot(base_Data, hue=sys.argv[3])
		plot.savefig(sys.argv[13])
		plt.close('all')

except Exception as e:
	with open(r"D:\College\Learning\MachineLearningModelCreator\DataSets\outs.txt", 'w', encoding='utf-8') as output_file:
		output_file.write("==================================================\n")
		output_file.write("           PYTHON PIPELINE CRASH LOG              \n")
		output_file.write("==================================================\n\n")
		
		# Write the short summary of the error
		output_file.write(f"Error Type & Message:\n{type(e).__name__}: {str(e)}\n\n")
		
		# Write the full multi-line stack trace (Line numbers, functions, etc.)
		output_file.write("Detailed Stack Trace:\n")
		output_file.write(traceback.format_exc())