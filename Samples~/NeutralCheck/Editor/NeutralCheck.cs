using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HumanoidLocomotion.Samples
{
    public static class NeutralCheck
    {
        [MenuItem("Tools/Humanoid Locomotion/Run Neutral Check")]
        public static void Run()
        {
            bool backward = false;
            Verify(Mathf.Abs(LocomotionFacing.Split(Vector3.right, ref backward) - 90f) < .1f && !backward, "sideways");
            Verify(Mathf.Abs(LocomotionFacing.Split(Vector3.back, ref backward)) < .1f && backward, "backwards");
            Verify(Mathf.Abs(LocomotionFacing.Split(Vector3.right, ref backward) + 90f) < .1f && backward, "hysteresis");
            Verify(LocomotionFacing.Split(Vector3.zero, ref backward) == 0f && !backward, "idle");

            var root = new GameObject("NeutralHumanoid");
            var rig = new List<Transform> { root.transform };
            var bones = new List<HumanBone>();
            Avatar avatar = null;
            AnimationClip clip = null;
            try
            {
                Transform Bone(HumanBodyBones id, Transform parent, Vector3 position)
                {
                    var t = new GameObject(id.ToString()).transform;
                    t.SetParent(parent, false);
                    t.localPosition = position;
                    rig.Add(t);
                    var human = new HumanBone { boneName = t.name, humanName = HumanTrait.BoneName[(int)id] };
                    human.limit.useDefaultValues = true;
                    bones.Add(human);
                    return t;
                }

                var hips = Bone(HumanBodyBones.Hips, root.transform, new Vector3(0, 1, 0));
                var spine = Bone(HumanBodyBones.Spine, hips, Vector3.up * .2f);
                var chest = Bone(HumanBodyBones.Chest, spine, Vector3.up * .2f);
                var neck = Bone(HumanBodyBones.Neck, chest, Vector3.up * .2f);
                Bone(HumanBodyBones.Head, neck, Vector3.up * .14f);

                Transform Leg(bool left)
                {
                    float sign = left ? -1f : 1f;
                    var upper = Bone(left ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg, hips, new Vector3(.14f * sign, -.1f, 0));
                    var lower = Bone(left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg, upper, new Vector3(0, -.43f, .02f));
                    return Bone(left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot, lower, new Vector3(0, -.42f, -.02f));
                }
                void Arm(bool left)
                {
                    float sign = left ? -1f : 1f;
                    var upper = Bone(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm, chest, new Vector3(.2f * sign, .12f, 0));
                    var lower = Bone(left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm, upper, Vector3.right * (.3f * sign));
                    Bone(left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand, lower, Vector3.right * (.25f * sign));
                }
                var left = Leg(true);
                Leg(false);
                Arm(true);
                Arm(false);
                var skeleton = rig.ConvertAll(t => new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale });
                avatar = AvatarBuilder.BuildHumanAvatar(root, new HumanDescription { human = bones.ToArray(), skeleton = skeleton.ToArray(), upperArmTwist = .5f, lowerArmTwist = .5f, upperLegTwist = .5f, lowerLegTwist = .5f });
                Verify(avatar && avatar.isValid && avatar.isHuman, "neutral Avatar");
                root.AddComponent<Animator>().avatar = avatar;
                var head = neck.GetChild(0);
                var headBefore = head.rotation;
                var hipsBefore = hips.rotation;
                LocomotionFacing.ApplyPose(hips, spine, chest, head, root.transform.up, 45f);
                Verify(Mathf.Abs(Quaternion.Angle(hips.rotation, hipsBefore) - 45f) < .1f && Quaternion.Angle(head.rotation, headBefore) < .1f, "hips turn while head direction is preserved");
                LocomotionFacing.ApplyPose(hips, spine, chest, head, root.transform.up, -45f);
                clip = new AnimationClip { name = "NeutralStep", frameRate = 60f, legacy = true };
                var path = AnimationUtility.CalculateTransformPath(left, root.transform);
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), "m_LocalPosition.z"), AnimationCurve.Linear(0, -.02f, 1, 1.98f));
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), "m_LocalPosition.y"), new AnimationCurve(new Keyframe(0, -.42f), new Keyframe(.5f, -.42f), new Keyframe(1, -.22f)));
                Verify(FootSpeed.TryMeasure(root, clip, out var speed) && Mathf.Abs(speed - 2f) < .1f, $"planted-foot speed (expected 2 m/s, got {speed})");
                Verify(!FootSpeed.TryMeasure(root, null, out _), "invalid clip");
                Debug.Log($"HUMANOID_LOCOMOTION_CHECKS_PASSED: four direction checks, neutral humanoid pose, {speed:F2} m/s and invalid-clip check.");
            }
            finally
            {
                Object.DestroyImmediate(root);
                if (avatar) Object.DestroyImmediate(avatar);
                if (clip) Object.DestroyImmediate(clip);
            }
        }

        static void Verify(bool ok, string description)
        {
            if (!ok) throw new InvalidOperationException("Neutral check failed: " + description);
        }
    }
}
