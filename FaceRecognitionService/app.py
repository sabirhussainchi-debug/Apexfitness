import os
import cv2
import numpy as np
import base64
from flask import Flask, request, jsonify
import face_recognition

app = Flask(__name__)

# Path pointing to your ASP.NET project's wwwroot uploads folder
# Path pointing to your ASP.NET project's wwwroot uploads folder
MEMBERS_PHOTOS_DIR = "D:/sabir uni/Project/ApexFitness-Project/ApexFitnessProject/wwwroot/uploads/member_photos"

@app.route('/verify-face', methods=['POST'])
def verify_face():
    data = request.json
    if 'image' not in data or 'gymId' not in data:
        return jsonify({"success": False, "message": "Missing image or gymId"})

    gym_id = data['gymId']
    
    try:
        # Decode base64 image coming from the web client camera
        img_data = data['image'].split(',')[1]
        np_arr = np.frombuffer(base64.b64decode(img_data), np.uint8)
        unknown_image = cv2.imdecode(np_arr, cv2.IMREAD_COLOR)
        
        # Detect faces in the captured frame
        unknown_encodings = face_recognition.face_encodings(unknown_image)  
        if len(unknown_encodings) == 0:
            return jsonify({"success": False, "message": "No face detected in the frame."})
        
        unknown_encoding = unknown_encodings[0]

        if not os.path.exists(MEMBERS_PHOTOS_DIR):
            return jsonify({"success": False, "message": "Photos directory not found."})

        # Loop through member photos belonging to this specific gym
        for filename in os.listdir(MEMBERS_PHOTOS_DIR):
            if filename.startswith(f"gym_{gym_id}_member_"):
                member_id_str = filename.split('_')[3].split('.')[0]
                photo_path = os.path.join(MEMBERS_PHOTOS_DIR, filename)
                
                known_image = face_recognition.load_image_file(photo_path)
                known_encodings = face_recognition.face_encodings(known_image)
                
                if len(known_encodings) > 0:
                    # Compare the captured face with the saved member photo
                    match = face_recognition.compare_faces([known_encodings[0]], unknown_encoding, tolerance=0.5)
                    if match[0]:
                        return jsonify({"success": True, "memberId": int(member_id_str)})

        return jsonify({"success": False, "message": "Face not recognized."})
    
    except Exception as e:
        return jsonify({"success": False, "message": str(e)})

if __name__ == '__main__':
    app.run(host='127.0.0.1', port=5001, debug=True)