//-----------------------------------------------------------------------
// <copyright file="ObjectController.cs" company="Google LLC">
// Copyright 2020 Google LLC
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
// </copyright>
//-----------------------------------------------------------------------

using System.Collections;
using UnityEngine;

/// <summary>
/// Controls target objects behaviour.
/// </summary>
public class ObjectController : MonoBehaviour
{
    /// <summary>
    /// The material to use when this object is inactive (not being gazed at).
    /// </summary>
    /// 
    public AudioSource audioEquip;
    public Transform holdPosition; // assign this in the inspector (child of player/camera)
    public Material InactiveMaterial;

    /// <summary>
    /// The material to use when this object is active (gazed at).
    /// </summary>
    public Material GazedAtMaterial;

    // The objects are about 1 meter in radius, so the min/max target distance are
    // set so that the objects are always within the room (which is about 5 meters
    // across).
    private const float _minObjectDistance = 2.5f;
    private const float _maxObjectDistance = 3.5f;
    private const float _minObjectHeight = 0.5f;
    private const float _maxObjectHeight = 3.5f;

    private Renderer _myRenderer;
    private Vector3 _startingPosition;

    /// <summary>
    /// Start is called before the first frame update.
    /// </summary>
    public void Start()
    {
        _startingPosition = transform.parent.localPosition;
        _myRenderer = GetComponent<Renderer>();
        SetMaterial(false);
    }


    public void PickUpItem()
    {
        if (holdPosition.childCount > 0)
        {
            Transform firstChild = holdPosition.GetChild(0);

            Rigidbody childRb = firstChild.GetComponent<Rigidbody>();
            childRb.isKinematic = false;


            // 2. Place it in front of the camera
            Camera cam = Camera.main; // get the main camera

            // Position 2 units in front of the camera
            firstChild.position = cam.transform.position + cam.transform.forward * 1f;

            // Optional: reset rotation so it matches the camera’s forward
            firstChild.rotation = Quaternion.identity;
            Collider firstChildCol = firstChild.GetComponent<Collider>();
            if (firstChildCol != null) firstChildCol.enabled = true;
            firstChild.SetParent(null);
                



        }
        
        Rigidbody transformRb = transform.GetComponentInChildren<Rigidbody>();
        transformRb.isKinematic = true;
        transform.SetParent(holdPosition);
        audioEquip.Play();

        // Reset local position and rotation so it aligns with the hold position
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        // Optional: disable collider if you don’t want it interfering with gaze
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

    }

    /// <summary>
    /// This method is called by the Main Camera when it starts gazing at this GameObject.
    /// </summary>
    public void OnPointerEnter()
    {
        SetMaterial(true);
    }

    /// <summary>
    /// This method is called by the Main Camera when it stops gazing at this GameObject.
    /// </summary>
    public void OnPointerExit()
    {
        SetMaterial(false);
    }

    /// <summary>
    /// This method is called by the Main Camera when it is gazing at this GameObject and the screen
    /// is touched.
    /// </summary>
    public void OnPointerClick()
    {
        PickUpItem();
    }

    /// <summary>
    /// Sets this instance's material according to gazedAt status.
    /// </summary>
    ///
    /// <param name="gazedAt">
    /// Value `true` if this object is being gazed at, `false` otherwise.
    /// </param>
    private void SetMaterial(bool gazedAt)
    {
        if (InactiveMaterial != null && GazedAtMaterial != null)
        {
            _myRenderer.material = gazedAt ? GazedAtMaterial : InactiveMaterial;
        }
    }
}
