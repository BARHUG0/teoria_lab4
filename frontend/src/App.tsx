import Dagre from "@dagrejs/dagre";
import { useCallback, useEffect } from "react";
import {
  ReactFlow,
  ReactFlowProvider,
  Panel,
  Controls,
  Background,
  BackgroundVariant,
  useNodesState,
  useEdgesState,
  useReactFlow,
  useNodesInitialized,
} from "@xyflow/react";

import { useRegexFetch } from "./hooks/useRegexFetch.ts";

import { nodeTypes } from "./components/CircularNode.tsx";

import { initialNodes, initialEdges } from "./nodes-edges.js";

const getLayoutedElements = (nodes, edges, options) => {
  const dagreGraph = new Dagre.graphlib.Graph().setDefaultEdgeLabel(() => ({}));
  dagreGraph.setGraph({ rankdir: options.direction });

  edges.forEach((edge) => dagreGraph.setEdge(edge.source, edge.target));
  nodes.forEach((node) =>
    dagreGraph.setNode(node.id, {
      width: node.measured?.width ?? 0,
      height: node.measured?.height ?? 0,
    }),
  );

  Dagre.layout(dagreGraph);

  return {
    nodes: nodes.map((node) => {
      const position = dagreGraph.node(node.id);
      // We are shifting the dagre node position (anchor=center center) to the top left
      // so it matches the React Flow node anchor point (top left).
      const x = position.x - (node.measured?.width ?? 0) / 2;
      const y = position.y - (node.measured?.height ?? 0) / 2;

      return { ...node, position: { x, y } };
    }),
    edges,
  };
};

const LayoutFlow = ({ initialNodes, initialEdges, direction, label }) => {
  const { fitView } = useReactFlow();
  const nodesInitialized = useNodesInitialized();
  const [nodes, setNodes, onNodesChange] = useNodesState(initialNodes);
  const [edges, setEdges, onEdgesChange] = useEdgesState(initialEdges);

  const onLayout = useCallback(
    (direction) => {
      const layouted = getLayoutedElements(nodes, edges, { direction });

      setNodes([...layouted.nodes]);
      setEdges([...layouted.edges]);

      fitView();
    },
    [nodes, edges],
  );

  useEffect(() => {
    if (nodesInitialized) {
      onLayout(direction);
    }
  }, [nodesInitialized]);

  return (
    <ReactFlow
      nodes={nodes}
      edges={edges}
      nodeTypes={nodeTypes}
      onNodesChange={onNodesChange}
      onEdgesChange={onEdgesChange}
      fitView
    >
      <Controls />
      <Background variant={BackgroundVariant.Cross} />
      <Panel position="top-left">
        <button
          className="bg-amber-500 p-2 ml-4"
          onClick={() => onLayout(direction)}
        >
          Restart layout
        </button>
      </Panel>
      <Panel position="top-center">{label}</Panel>
    </ReactFlow>
  );
};

export default function () {
  const regex = "(a|b*)";
  const regexFetch = useRegexFetch(regex);

  const regexTranformComponent = !regexFetch ? (
    <p> Loading ...</p>
  ) : (
    <div>
      <p>Original: {regexFetch.original}</p>
      <p>Original: {regexFetch.formatted}</p>
      <p>Original: {regexFetch.postfix}</p>
      <p>Original: {regexFetch.simplifiedPostfix}</p>
    </div>
  );

  return (
    <div className=" flex flex-col justify-center items-center">
      <h1>Regular Expression</h1>
      {regexTranformComponent}
      <div className="w-screen h-screen">
        <div className="w-3/5 h-3/5 mx-auto">
          <ReactFlowProvider>
            <LayoutFlow
              initialEdges={initialEdges}
              initialNodes={initialNodes}
              direction="TB"
              label="Expression Tree"
            />
          </ReactFlowProvider>
        </div>
      </div>
      <div className="w-screen h-screen bg-blue-800">
        <div className="w-3/5 h-3/5 mx-auto ">
          <ReactFlowProvider>
            <LayoutFlow
              initialEdges={Array.from(initialEdges)}
              initialNodes={Array.from(initialNodes)}
              direction="LR"
              label="Finite Non-Deterministic Automaton"
            />
          </ReactFlowProvider>
        </div>
      </div>
    </div>
  );
}
