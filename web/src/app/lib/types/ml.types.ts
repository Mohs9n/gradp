export interface MLMRIResponse {
    presence_prediction: {
        prediction: string;
        confidence: number;
    };
    class_prediction: {
        prediction: string;
        confidence: number;
    } | undefined;
}

export interface MRIScanHistoryResponse {
    id: number;
    patientId: string;
    scanPictureUrl: string;
    scanTime: string;
    modelResult: MLMRIResponse;
}

export interface ModelSymptomHistoryResponse {
    id: number;
    patientId: string;
    modelResult: SymptomsModelResult;
    createdAt: string;
}

export interface SymptomsModelDetailsResponse {
  id: number;
  patientId: string;
  modelResult: SymptomsModelResult;
  createdAt: string;
  userRequest:{
    symptoms: {
    name: string,
    answers: {
      severity: string;
      duration: string;
      progression: string;
    }
  }[] 
  } ;
}

export interface SymptomsModelResult {
  probability: number;
  risk: string;
}

export interface SymptomsModelRequest {
    symptoms: ModelSymptomDto[]
}

export interface ModelSymptomDto {
    name: string,
    answers: SymptomAnswers
}

export interface Symptom {
    id: number;
    name: string;
    description: string;
    questions: {
        severity: string;
        duration: string;
        progression: string;
    };
}

export interface SymptomAnswers {
    severity: SeverityEnum;
    duration: DurationEnum;
    progression: ProgressionEnum;
}

export enum SeverityEnum {
    None = 0,
    Mild = 1,
    Moderate = 2,
    Severe = 3,
}

export enum DurationEnum {
    None = 0,
    Weeks = 1,
    Months = 2,
    Year = 3,
}

export enum ProgressionEnum {
    Stable = 0,
    Worsening = 1,
}

export const symptoms: Symptom[] = [
    {
      id: 1,
      name: "Headaches",
      description: "Headaches are feelings of pain in your head. They can be dull, sharp, throbbing, or constant.",
      questions: {
        severity: "How bad have your headaches been recently?",
        duration: "How would you rate the duration you've experienced headaches?",
        progression: "Have your headaches been getting worse over time?"
      }
    },
    {
      id: 2,
      name: "Weakness",
      description: "Weakness means feeling less strong than usual in parts of your body, espicially your limbs, like an arm or a leg. It might feel heavy, clumsy, or difficult to move.",
      questions: {
        severity: "How would you rate any weakness you've felt in your body?",
        duration: "How would you rate the duration you've experienced this weakness?",
        progression: "Has the weakness been getting worse over time?"
      }
    },
    {
      id: 3,
      name: "Seizures",
      description: "Seizures are sudden bursts of uncontrolled electrical activity in the brain. They can cause shaking, muscle spasms, loss of consciousness, confusion, or strange sensations (like smells or sights that aren't there).",
      questions: {
        severity: "If you've had seizures, how would you rate their severity or impact?",
        duration: "How would you rate how long seizures have been an issue?",
        progression: "Have the seizures been getting worse (more frequent or more severe) over time?"
      }
    },
    {
      id: 4,
      name: "Vomiting",
      description: "Vomiting is throwing up, forcing the contents of your stomach out through your mouth. It can happen with or without feeling nauseous (sick to your stomach) first.",
      questions: {
        severity: "How would you rate any vomiting you've experienced?",
        duration: "How would you rate the duration you've experienced vomiting?",
        progression: "Has the vomiting been getting worse or more frequent over time?"
      }
    },
    {
      id: 5,
      name: "Fatigue",
      description: "Fatigue is more than just feeling tired. It's an extreme lack of energy or feeling exhausted, which doesn't always get better with rest.",
      questions: {
        severity: "How would you rate your fatigue?",
        duration: "How would you rate the duration you've experienced this fatigue?",
        progression: "Has the fatigue been getting worse over time?"
      }
    },
    {
      id: 6,
      name: "Drowsiness",
      description: "Drowsiness is feeling unusually sleepy or finding it hard to stay awake during the day, even if you got sleep the night before.",
      questions: {
        severity: "How would you rate your drowsiness?",
        duration: "How would you rate the duration you've experienced drowsiness?",
        progression: "Has the drowsiness been getting worse over time?"
      }
    },
    {
      id: 7,
      name: "Memory Problems",
      description: "Memory problems mean having trouble remembering things you normally would, like recent conversations, appointments, or where you put things.",
      questions: {
        severity: "How would you rate any memory problems?",
        duration: "How would you rate the duration you've noticed memory problems?",
        progression: "Have your memory problems been getting worse over time?"
      }
    },
    {
      id: 8,
      name: "Cognitive Changes",
      description: "Cognitive changes refer to difficulties with thinking processes. This could include trouble concentrating, feeling confused, difficulty making decisions, or changes in personality or behavior.",
      questions: {
        severity: "How would you rate any changes in your thinking?",
        duration: "How would you rate the duration you've noticed these cognitive changes?",
        progression: "Have these thinking difficulties been getting worse over time?"
      }
    },
    {
      id: 9,
      name: "Visual Disturbances",
      description: "Visual disturbances are problems with your eyesight. This could be blurry vision, double vision, seeing flashing lights or spots, or losing part of your field of vision.",
      questions: {
        severity: "How would you rate any visual disturbances?",
        duration: "How would you rate the duration you've experienced these vision problems?",
        progression: "Have your vision problems been getting worse over time?"
      }
    },
    {
      id: 10,
      name: "Balance Problems",
      description: "Balance problems mean feeling unsteady on your feet, dizzy, or like you might fall. You might find yourself needing to hold onto things when walking.",
      questions: {
        severity: "How would you rate your balance problems?",
        duration: "How would you rate the duration you've had balance problems?",
        progression: "Have your balance problems been getting worse over time?"
      }
    },
    {
      id: 11,
      name: "Disturbed Sleep",
      description: "Disturbed sleep means having trouble with your sleep pattern. This could be difficulty falling asleep, waking up often during the night, waking up too early, or not feeling rested after sleeping.",
      questions: {
        severity: "How would you rate your sleep disturbances?",
        duration: "How would you rate the duration you've had sleep problems?",
        progression: "Have your sleep problems been getting worse over time?"
      }
    },
    {
      id: 12,
      name: "Distress",
      description: "Distress refers to feeling very upset, anxious, worried, or overwhelmed emotionally. It's a strong feeling of mental or emotional suffering.",
      questions: {
        severity: "How would you rate your level of distress?",
        duration: "How would you rate the duration you've felt distressed?",
        progression: "Has this feeling of distress been getting worse over time?"
      }
    },
    {
      id: 13,
      name: "Sadness",
      description: "Sadness is feeling down, unhappy, or blue. It might include losing interest or pleasure in activities you usually enjoy.",
      questions: {
        severity: "How would you rate any feelings of sadness?",
        duration: "How would you rate the duration you've felt sad?",
        progression: "Has this feeling of sadness been getting worse over time?"
      }
    },
    {
      id: 14,
      name: "Pain",
      description: "Pain refers to physical discomfort or aching anywhere in your body (other than headaches, which we asked about separately). It could be related to the condition, treatment, or other causes.",
      questions: {
        severity: "Aside from headaches, how would you rate any other pain you've experienced?",
        duration: "How would you rate the duration you've had this pain?",
        progression: "Has this pain been getting worse over time?"
      }
    },
    {
      id: 15,
      name: "Irritability",
      description: "Irritability means feeling easily annoyed, angered, or frustrated. You might find yourself having a shorter temper than usual.",
      questions: {
        severity: "How would you rate your irritability?",
        duration: "How would you rate the duration you've felt irritable?",
        progression: "Has this irritability been getting worse over time?"
      }
    },
    {
      id: 16,
      name: "Difficulty Speaking",
      description: "Difficulty speaking means having trouble forming words, slurring your speech, speaking slowly, or finding the right words to express yourself.",
      questions: {
        severity: "How would you rate any difficulty speaking?",
        duration: "How would you rate the duration you've had difficulty speaking?",
        progression: "Has the difficulty speaking been getting worse over time?"
      }
    },
    {
      id: 17,
      name: "Dry Mouth",
      description: "Dry mouth is the feeling that there isn't enough saliva (spit) in your mouth. It can feel sticky, uncomfortable, and make it hard to swallow or talk. This can sometimes be a side effect of treatments.",
      questions: {
        severity: "How would you rate dry mouth?",
        duration: "How would you rate the duration you've experienced dry mouth?",
        progression: "Has the dry mouth been getting worse over time?"
      }
    }
  ];
