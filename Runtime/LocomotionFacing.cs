using UnityEngine;
namespace HumanoidLocomotion
{
    [RequireComponent(typeof(Animator))]
    public sealed class LocomotionFacing : MonoBehaviour
    {
        [SerializeField] string playbackParameter = "MoveDir";
        Animator animator;
        Transform hips, spine, chest, head;
        float angle, target;
        bool backward, hasPlayback;
        int playbackId;

        void Awake()
        {
            animator = GetComponent<Animator>();
            if (!animator.isHuman) { enabled = false; return; }
            hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            spine = animator.GetBoneTransform(HumanBodyBones.Spine);
            chest = animator.GetBoneTransform(HumanBodyBones.Chest);
            head = animator.GetBoneTransform(HumanBodyBones.Head);
            if (!hips || !spine) { enabled = false; return; }
            playbackId = Animator.StringToHash(playbackParameter ?? "");
            foreach (var parameter in animator.parameters)
                if (parameter.nameHash == playbackId && parameter.type == AnimatorControllerParameterType.Float)
                    hasPlayback = true;
        }

        public static float Split(Vector3 localVelocity, ref bool backward)
        {
            localVelocity.y = 0f;
            if (localVelocity.sqrMagnitude < 0.09f) { backward = false; return 0f; }
            var angle = Mathf.Atan2(localVelocity.x, localVelocity.z) * Mathf.Rad2Deg;
            backward = Mathf.Abs(angle) > (backward ? 80f : 100f);
            return backward ? Mathf.DeltaAngle(180f, angle) : angle;
        }

        public void SetVelocity(Vector3 localVelocity, bool turnLegs = true)
        {
            target = turnLegs ? Split(localVelocity, ref backward) : 0f;
            if (!turnLegs) backward = false;
            if (hasPlayback) animator.SetFloat(playbackId, backward ? -1f : 1f);
        }

        void LateUpdate()
        {
            angle = Mathf.Lerp(angle, target, 1f - Mathf.Exp(-12f * Time.deltaTime));
            if (Mathf.Abs(angle) < 0.5f) return;
            ApplyPose(hips, spine, chest, head, transform.up, angle);
        }

        public static void ApplyPose(Transform hips, Transform spine, Transform chest, Transform head, Vector3 up, float angle)
        {
            var headRotation = head ? head.rotation : Quaternion.identity;
            hips.rotation = Quaternion.AngleAxis(angle, up) * hips.rotation;
            float compensation = chest ? -angle * .5f : -angle;
            spine.rotation = Quaternion.AngleAxis(compensation, up) * spine.rotation;
            if (chest) chest.rotation = Quaternion.AngleAxis(compensation, up) * chest.rotation;
            if (head) head.rotation = headRotation;
        }
    }
}
