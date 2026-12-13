import json, pathlib, re, unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]

class SignatureScopeContract(unittest.TestCase):
    def test_endpoint_scope_contract(self):
        source = (ROOT / "src/Dhole.Content.Api/Endpoints/EmailSignatureEndpoints.cs").read_text()
        names = (ROOT / "src/Dhole.Content.Api/Authorization/SignatureScopeNames.cs").read_text()
        contract = json.loads((ROOT / "docs/security/signature-scope-contract.json").read_text())
        constants = dict(re.findall(r'const string (\w+) = "([^"]+)";', names))
        routes = list(re.finditer(r'group\.Map(Get|Post|Put|Patch|Delete)\("([^"]+)"', source))
        actual = []
        for i, route in enumerate(routes):
            segment = source[route.start():routes[i+1].start() if i+1 < len(routes) else len(source)]
            policies = re.findall(r'\.RequireScope\(SignatureScopeNames\.(\w+)\)', segment)
            self.assertEqual(len(policies), 1)
            actual.append((route[1].upper(), route[2], constants[policies[0]]))
        self.assertEqual(actual, [(e["method"], e["relativeRoute"], e["scope"]) for e in contract["endpoints"]])
        self.assertEqual(len(actual), len(set(x[2] for x in actual)))
        self.assertIn(".RequireScope(SignatureScopeNames.View)", source[:routes[0].start()])
        self.assertNotIn('"cms.', names)
        self.assertNotIn('"content.signatures.', names)

if __name__ == "__main__":
    unittest.main()
