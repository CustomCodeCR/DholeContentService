from pathlib import Path
import unittest

class SignatureDeploymentTests(unittest.TestCase):
    def test_both_workflows_use_exact_compose_images(self):
        for target in ("staging", "production"):
            workflow = Path(f".github/workflows/deploy-{target}.yml").read_text()
            self.assertIn("dhole/content-api:", workflow)
            self.assertIn("dhole/content-workers:", workflow)
            self.assertNotIn("dhole/dhole-content", workflow)
            self.assertIn("--pull never content-api content-workers", workflow)
            self.assertIn("{{.Image}}", workflow)
            self.assertIn("GET POST", workflow)
            self.assertIn('d["module"]=="email-signatures"', workflow)
            self.assertNotIn("git push origin --delete", workflow)

if __name__ == "__main__":
    unittest.main()
