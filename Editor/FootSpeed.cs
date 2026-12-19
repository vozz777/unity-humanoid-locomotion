using System.Collections.Generic;
using UnityEngine;

namespace HumanoidLocomotion
{
    public static class FootSpeed
    {
        public static bool TryMeasure(GameObject model, AnimationClip clip, out float metresPerSecond)
        {
            metresPerSecond = 0f;
            if (!model || !clip || clip.length <= 0f || !model.TryGetComponent<Animator>(out var source) || !source.isHuman)
                return false;

            // Preview sampling must not instantiate gameplay scripts from the input model.
            var map = new Dictionary<Transform, Transform>();
            var preview = new GameObject(model.name) { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                CopyHierarchy(model.transform, preview.transform, map);
                var animator = preview.AddComponent<Animator>();
                animator.avatar = source.avatar;
                var sourceLeft = source.GetBoneTransform(HumanBodyBones.LeftFoot);
                var sourceRight = source.GetBoneTransform(HumanBodyBones.RightFoot);
                if (!sourceLeft || !sourceRight || !map.TryGetValue(sourceLeft, out var left) ||
                    !map.TryGetValue(sourceRight, out var right)) return false;
                var values = new List<float>();
                int count = Mathf.Clamp(Mathf.CeilToInt(clip.length * 60f), 2, 3600);
                float dt = clip.length / count;
                float scale = model.transform.lossyScale.x;
                if (scale <= 0f || Mathf.Abs(model.transform.lossyScale.y - scale) > .001f ||
                    Mathf.Abs(model.transform.lossyScale.z - scale) > .001f) return false;
                SampleFoot(left, preview, clip, count, dt, scale, values);
                SampleFoot(right, preview, clip, count, dt, scale, values);
                if (values.Count == 0) return false;
                values.Sort();
                int mid = values.Count / 2;
                metresPerSecond = values.Count % 2 == 0 ? (values[mid - 1] + values[mid]) * .5f : values[mid];
                return true;
            }
            finally { Object.DestroyImmediate(preview); }
        }

        static void CopyHierarchy(Transform source, Transform target, Dictionary<Transform, Transform> map)
        {
            map.Add(source, target);
            foreach (Transform child in source)
            {
                var copy = new GameObject(child.name).transform;
                copy.SetParent(target, false);
                copy.SetLocalPositionAndRotation(child.localPosition, child.localRotation);
                copy.localScale = child.localScale;
                CopyHierarchy(child, copy, map);
            }
        }

        static void SampleFoot(Transform foot, GameObject preview, AnimationClip clip, int count,
                               float step, float scale, List<float> values)
        {
            if (foot.childCount > 0) foot = foot.GetChild(0);
            var positions = new Vector3[count + 1];
            float low = float.PositiveInfinity, high = float.NegativeInfinity;
            for (int i = 0; i <= count; i++)
            {
                clip.SampleAnimation(preview, i == count ? clip.length : i * step);
                var p = preview.transform.InverseTransformPoint(foot.position);
                positions[i] = p;
                low = Mathf.Min(low, p.y);
                high = Mathf.Max(high, p.y);
            }
            if (high - low < 0.0001f) return;
            float threshold = low + .12f * (high - low);
            for (int i = 1; i <= count; i++)
            {
                if (positions[i - 1].y > threshold || positions[i].y > threshold) continue;
                var delta = positions[i] - positions[i - 1];
                delta.y = 0f;
                values.Add(delta.magnitude * scale / step);
            }
        }
    }
}
