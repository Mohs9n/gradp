import tensorflow as tf
import numpy as np
import matplotlib.pyplot as plt
import seaborn as sns
from sklearn.metrics import confusion_matrix, classification_report
import os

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

# Directories
train_dir = './training/data/BT_classes/Training'
test_dir  = './training/data/BT_classes/Testing'

# ---------------------------
# Load Datasets
# ---------------------------
# Training dataset with a validation split
train_ds = tf.keras.utils.image_dataset_from_directory(
    train_dir,
    validation_split=0.2,
    subset="training",
    seed=123,
    image_size=(img_height, img_width),
    batch_size=batch_size
)

val_ds = tf.keras.utils.image_dataset_from_directory(
    train_dir,
    validation_split=0.2,
    subset="validation",
    seed=123,
    image_size=(img_height, img_width),
    batch_size=batch_size
)

# Testing dataset: if you want to use the entire test folder, you can remove validation_split.
# Here we follow your original pattern, but feel free to adjust.
test_ds = tf.keras.utils.image_dataset_from_directory(
    test_dir,
    validation_split=0.2,
    subset="validation",
    seed=123,
    image_size=(img_height, img_width),
    batch_size=batch_size
)

class_names = train_ds.class_names
print("Class names:", class_names)


# # ---------------------------
# # Visualize Training and Test Data Distribution
# # ---------------------------

# def plot_data_distribution(dataset, class_names, title, save_path):
#     """
#     Plots the distribution of classes in a dataset.
    
#     Args:
#         dataset: TensorFlow dataset object.
#         class_names: List of class names.
#         title: Title of the plot.
#         save_path: Path to save the figure.
#     """
#     # Count occurrences of each class
#     class_counts = {class_name: 0 for class_name in class_names}
#     for _, labels in dataset.unbatch():
#         class_counts[class_names[labels.numpy()]] += 1
    
#     # Convert counts to a list
#     counts = [class_counts[class_name] for class_name in class_names]
    
#     # Plot the distribution
#     plt.figure(figsize=(8, 5))
#     sns.barplot(x=class_names, y=counts, palette='viridis')
#     plt.title(title)
#     plt.xlabel('Class')
#     plt.ylabel('Number of Samples')
#     plt.xticks(rotation=45)
#     plt.tight_layout()
#     plt.savefig(save_path)
#     # plt.show()

# # Save figures for training and test data distribution
# train_distribution_save_path = './training/figs/bt_cls_imp/train_data_distribution.png'
# test_distribution_save_path = './training/figs/bt_cls_imp/test_data_distribution.png'

# plot_data_distribution(train_ds, class_names, "Training Data Distribution", train_distribution_save_path)
# plot_data_distribution(test_ds, class_names, "Test Data Distribution", test_distribution_save_path)



# ---------------------------
# Optimize Dataset Performance
# ---------------------------
AUTOTUNE = tf.data.AUTOTUNE
train_ds = train_ds.cache().prefetch(buffer_size=AUTOTUNE)
val_ds   = val_ds.cache().prefetch(buffer_size=AUTOTUNE)
test_ds  = test_ds.cache().prefetch(buffer_size=AUTOTUNE)

# ---------------------------
# Data Augmentation (Optional)
# ---------------------------
# Enable data augmentation only during training
data_augmentation = tf.keras.Sequential([
    tf.keras.layers.RandomFlip("horizontal_and_vertical"),
    tf.keras.layers.RandomRotation(0.2),
    tf.keras.layers.RandomZoom(0.1),
])

# ---------------------------
# Build the Model
# ---------------------------
model = tf.keras.Sequential([
    # Optional: Apply data augmentation. Remove this layer if you don't need it.
    data_augmentation,
    
    # Normalization layer (ensures pixel values are in [0, 1])
    tf.keras.layers.Rescaling(1/255, input_shape=(img_height, img_width, 3)),
    
    # Convolutional base
    tf.keras.layers.Conv2D(32, (7, 7), activation='relu'),
    tf.keras.layers.MaxPooling2D((2, 2)),
    
    tf.keras.layers.Conv2D(64, (5, 5), activation='relu'),
    tf.keras.layers.MaxPooling2D((2, 2)),
    
    tf.keras.layers.Conv2D(128, (3, 3), activation='relu'),
    tf.keras.layers.MaxPooling2D((2, 2)),
    
    tf.keras.layers.Conv2D(512, (3, 3), padding='same', activation='relu'),
    tf.keras.layers.MaxPooling2D((2, 2)),
    
    tf.keras.layers.Flatten(),
    tf.keras.layers.Dense(128, activation='relu'),
    tf.keras.layers.Dropout(0.1),
    tf.keras.layers.Dense(len(class_names), activation='softmax')
])
model.summary()

lr_scheduler = tf.keras.callbacks.ReduceLROnPlateau(
    monitor='val_loss',
    factor=0.5,
    patience=5,
    min_lr=1e-6
)

# ---------------------------
# Compile the Model
# ---------------------------
optimizer = tf.keras.optimizers.Adamax(learning_rate=0.001)
model.compile(
    optimizer=optimizer,
    loss=tf.keras.losses.SparseCategoricalCrossentropy(from_logits=False),
    metrics=['accuracy']
)

# ---------------------------
# Callbacks for Training
# ---------------------------
callbacks = [
    tf.keras.callbacks.EarlyStopping(monitor='val_loss', patience=10, restore_best_weights=True),
    tf.keras.callbacks.ModelCheckpoint("best_model_cls.keras", monitor='val_loss', save_best_only=True),
    lr_scheduler
]

# ---------------------------
# Train the Model
# ---------------------------
epochs = 100
history = model.fit(
    train_ds,
    validation_data=val_ds,
    epochs=epochs,
    callbacks=callbacks
)

# ---------------------------
# Evaluate the Model
# ---------------------------
print("\nEvaluation on Training Dataset:")
train_loss, train_acc = model.evaluate(train_ds)

print("\nEvaluation on Validation Dataset:")
val_loss, val_acc = model.evaluate(val_ds)

print("\nEvaluation on Test Dataset:")
test_loss, test_acc = model.evaluate(test_ds)

# ---------------------------
# Save the Model
# ---------------------------
# Using model.save() to export the model as a TensorFlow SavedModel.
model.export("./training/saved_models/tumor_classes_imp")

# ---------------------------
# Visualizations & Reports
# ---------------------------
# Plot Training & Validation Accuracy and Loss
plt.figure(figsize=(12, 4))

# Accuracy Plot
plt.subplot(1, 2, 1)
plt.plot(history.history['accuracy'], label='Train Accuracy')
plt.plot(history.history['val_accuracy'], label='Validation Accuracy')
plt.xlabel('Epoch')
plt.ylabel('Accuracy')
plt.title('Training and Validation Accuracy')
plt.legend(loc='lower right')
# plt.savefig('./training/figs/bt_cls_imp/training_validation_accuracy_cls.png')

# Training Plots
plt.subplot(1, 2, 2)
plt.plot(history.history['loss'], label='Train Loss')
plt.plot(history.history['val_loss'], label='Validation Loss')
plt.xlabel('Epoch')
plt.ylabel('Loss')
plt.title('Training and Validation Loss')
plt.legend(loc='upper right')
plt.savefig('./training/figs/bt_cls_imp/training_plots_cls.png')
# plt.show()

# Generate Predictions on Validation Dataset
predictions = model.predict(val_ds)
predicted_classes = np.argmax(predictions, axis=1)
true_classes = np.concatenate([y for x, y in val_ds], axis=0)

# Confusion Matrix
cm = confusion_matrix(true_classes, predicted_classes)
plt.figure(figsize=(7, 5))
sns.heatmap(cm, annot=True, fmt='d', cmap='Blues',
            xticklabels=class_names, yticklabels=class_names)
plt.xlabel('Predicted')
plt.ylabel('True')
plt.title('Confusion Matrix')
plt.savefig('./training/figs/bt_cls_imp/confusion_matrix_cls.png')
# plt.show()

# Classification Report
report = classification_report(true_classes, predicted_classes, target_names=class_names)
with open('./training/figs/bt_cls_imp/classification_report_cls.txt', 'w') as f:
    f.write(report)



