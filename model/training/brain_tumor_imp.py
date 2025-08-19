import tensorflow as tf
import numpy as np
from sklearn.metrics import confusion_matrix, classification_report
import seaborn as sns

# import matplotlib
# matplotlib.use('Qt5Agg')
import matplotlib.pyplot as plt

# ---------------------------
# Set seeds for reproducibility
# ---------------------------
tf.random.set_seed(42)
np.random.seed(42)

# ---------------------------
# Parameters
# ---------------------------
batch_size = 128
img_height = 180
img_width = 180

# Directories for data
train_dir = "./training/data/brain_tumor/train"
test_dir = "./training/data/brain_tumor/test"

# ---------------------------
# Load datasets
# ---------------------------
# Split the training data into training and validation sets
train_ds = tf.keras.utils.image_dataset_from_directory(
    train_dir,
    validation_split=0.2,
    subset="training",
    seed=123,
    image_size=(img_height, img_width),
    batch_size=batch_size,
)

val_ds = tf.keras.utils.image_dataset_from_directory(
    train_dir,
    validation_split=0.2,
    subset="validation",
    seed=123,
    image_size=(img_height, img_width),
    batch_size=batch_size,
)

# Load the test dataset (without shuffling)
test_ds = tf.keras.utils.image_dataset_from_directory(
    test_dir,
    image_size=(img_height, img_width),
    batch_size=batch_size,
    shuffle=False
)


class_names = train_ds.class_names
print("Classes:", class_names)

# ---------------------------
# Visualize Training and Test Data Distribution
# ---------------------------

def plot_data_distribution(dataset, class_names, title, save_path):
    """
    Plots the distribution of classes in a dataset.
    
    Args:
        dataset: TensorFlow dataset object.
        class_names: List of class names.
        title: Title of the plot.
        save_path: Path to save the figure.
    """
    # Count occurrences of each class
    class_counts = {class_name: 0 for class_name in class_names}
    for _, labels in dataset.unbatch():
        class_counts[class_names[labels.numpy()]] += 1
    
    # Convert counts to a list
    counts = [class_counts[class_name] for class_name in class_names]
    
    # Plot the distribution
    plt.figure(figsize=(8, 5))
    sns.barplot(x=class_names, y=counts, palette='viridis')
    plt.title(title)
    plt.xlabel('Class')
    plt.ylabel('Number of Samples')
    plt.xticks(rotation=45)
    plt.tight_layout()
    plt.savefig(save_path)
    # plt.show()

# Save figures for training and test data distribution
train_distribution_save_path = './training/figs/bt_imp/train_data_distribution.png'
test_distribution_save_path = './training/figs/bt_imp/test_data_distribution.png'

plot_data_distribution(train_ds, class_names, "Training Data Distribution", train_distribution_save_path)
plot_data_distribution(test_ds, class_names, "Test Data Distribution", test_distribution_save_path)

# ---------------------------
# Optimize dataset performance
# ---------------------------
AUTOTUNE = tf.data.AUTOTUNE
train_ds = train_ds.cache().prefetch(buffer_size=AUTOTUNE)
val_ds   = val_ds.cache().prefetch(buffer_size=AUTOTUNE)
test_ds  = test_ds.cache().prefetch(buffer_size=AUTOTUNE)

# ---------------------------
# Data Augmentation
# ---------------------------
data_augmentation = tf.keras.Sequential([
    tf.keras.layers.RandomFlip("horizontal"),
    tf.keras.layers.RandomRotation(0.1),
    tf.keras.layers.RandomZoom(0.1),
])

# ---------------------------
# Build the Model
# ---------------------------
input_shape = (img_height, img_width, 3)
model = tf.keras.Sequential([
    # Data augmentation is only active during training
    data_augmentation,
    # Normalize pixel values to [0, 1]
    tf.keras.layers.Rescaling(1.0 / 255, input_shape=input_shape),

    # Convolutional layers
    tf.keras.layers.Conv2D(32, (3, 3), activation="relu"),
    tf.keras.layers.MaxPooling2D((2, 2)),
    
    tf.keras.layers.Conv2D(64, (3, 3), activation="relu"),
    tf.keras.layers.MaxPooling2D((2, 2)),

    tf.keras.layers.Conv2D(128, (3, 3), activation="relu"),
    tf.keras.layers.MaxPooling2D((2, 2)),
    
    tf.keras.layers.Conv2D(128, (3, 3), activation="relu"),
    tf.keras.layers.MaxPooling2D((2, 2)),

    tf.keras.layers.Flatten(),
    tf.keras.layers.Dense(256, activation="relu"),
    tf.keras.layers.Dropout(0.3),
    tf.keras.layers.Dense(len(class_names))  # Outputs logits
])

model.summary()

# lr_scheduler = tf.keras.callbacks.ReduceLROnPlateau(
#     monitor='val_loss',
#     factor=0.5,
#     patience=5,
#     min_lr=1e-6
# )

# ---------------------------
# Compile the Model
# ---------------------------
model.compile(
    optimizer=tf.keras.optimizers.Adam(),
    loss=tf.keras.losses.SparseCategoricalCrossentropy(from_logits=True),
    metrics=["accuracy"],
)

# ---------------------------
# Set up Callbacks
# ---------------------------
callbacks = [
    tf.keras.callbacks.EarlyStopping(monitor='val_loss', patience=3, restore_best_weights=True),
    tf.keras.callbacks.ModelCheckpoint('best_model.keras', monitor='val_loss', save_best_only=True),
    # lr_scheduler
]

# ---------------------------
# Train the Model
# ---------------------------
epochs = 200
history = model.fit(
    train_ds,
    validation_data=val_ds,
    epochs=epochs,
    callbacks=callbacks
)

# model.export("./training/saved_models/brain_tumor_imp")

# ---------------------------
# Evaluate the Model
# ---------------------------
print("\nEvaluation on Training Set:")
train_loss, train_acc = model.evaluate(train_ds)

print("\nEvaluation on Validation Set:")
val_loss, val_acc = model.evaluate(val_ds)

print("\nEvaluation on Test Set:")
test_loss, test_acc = model.evaluate(test_ds)

# ---------------------------
# Plot Training History
# ---------------------------
plt.figure(figsize=(12, 4))

# Accuracy plot
plt.subplot(1, 2, 1)
plt.plot(history.history['accuracy'], label='Train Accuracy')
plt.plot(history.history['val_accuracy'], label='Validation Accuracy')
plt.xlabel('Epoch')
plt.ylabel('Accuracy')
plt.title('Training & Validation Accuracy')
plt.legend()

# Loss plot
plt.subplot(1, 2, 2)
plt.plot(history.history['loss'], label='Train Loss')
plt.plot(history.history['val_loss'], label='Validation Loss')
plt.xlabel('Epoch')
plt.ylabel('Loss')
plt.title('Training & Validation Loss')
plt.legend()

plt.tight_layout()
plt.savefig('./training/figs/bt_imp/training_plots.png')
# plt.show()

# ---------------------------
# Confusion Matrix and Classification Report
# ---------------------------
# Get predictions for the test dataset
predictions = model.predict(test_ds)
predicted_classes = np.argmax(predictions, axis=1)

# Gather true labels from the test dataset
true_classes = np.concatenate([y for x, y in test_ds], axis=0)

# Compute confusion matrix
cm = confusion_matrix(true_classes, predicted_classes)
plt.figure(figsize=(7, 5))
sns.heatmap(cm, annot=True, fmt='d', cmap='Blues',
            xticklabels=class_names, yticklabels=class_names)
plt.xlabel('Predicted')
plt.ylabel('True')
plt.title('Test Confusion Matrix')
plt.savefig('./training/figs/bt_imp/confusion_matrix.png')
# plt.show()

# Save classification report to file
report = classification_report(true_classes, predicted_classes, target_names=class_names)
with open('./training/figs/bt_imp/classification_report.txt', 'w') as f:
    f.write(report)
print("\nClassification Report:\n", report)


